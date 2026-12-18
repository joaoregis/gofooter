using HarmonyLib;

namespace GofootMod.Patches;

// League editor (F1): enrol the human team in a competition of its country for NEXT season.
// Running competitions already have fixtures, so the change waits for the season change.
// Pending enrolments live in the career itself (save key below, saved like any other key).
// Applied after the game builds next season's team lists (entry rules + national cups):
// the weakest club of the target leaves; if the team sat in another competition of the same
// group (same scope with a division level, e.g. another national division or estadual), the
// club that left takes that spot, so every size stays the same.
public static class Leagues
{
    const string Key = "gofootmod_league_add"; // entries "teamId|leagueId"

    public record Row(string Id, string Name, int Teams, bool Now, bool Pending);

    static SDict? Save => Human.Offline ? SaveManager.Instance?.SaveData : null;
    static string T(GDict d, string k) => d.TryGetValue(k, out var v) ? v.AsString() : "";
    static double Elo(string id) =>
        SaveManager.Instance.TryGetTeamData(id, out var t) && t.TryGetValue("elo", out var e) &&
        e.VariantType is Godot.Variant.Type.Float or Godot.Variant.Type.Int ? e.AsDouble() : 500; // game default

    static string? HumanTeam(SDict save) =>
        save.TryGetValue("player_team_id", out var id) && Human.Team(id.AsString()) ? id.AsString() : null;

    static Godot.Collections.Array<string> Pending(SDict save) =>
        save.TryGetValue(Key, out var v) && v.VariantType == Godot.Variant.Type.Array
            ? v.AsGodotArray<string>() : new Godot.Collections.Array<string>();

    // Teams per league for the current season, as the game reads them.
    static Dictionary<string, List<string>> Current(SDict save)
    {
        var year = save.TryGetValue("current_year", out var y) ? y.AsInt32() : 0;
        var map = new Dictionary<string, List<string>>();
        if (save.TryGetValue("league_teams", out var lt) && lt.VariantType == Godot.Variant.Type.Array)
            foreach (var m in lt.AsGodotArray<GDict>())
                if ((!m.TryGetValue("season", out var s) || s.AsInt32() == year) && m.TryGetValue("teams", out var teams))
                    map[T(m, "league_id")] = teams.AsGodotArray().Select(x => x.AsString()).ToList();
        return map;
    }

    public static List<Row> List()
    {
        if (Save is not { } save || HumanTeam(save) is not { } team ||
            !SaveManager.Instance.TryGetTeamData(team, out var t)) return new();
        var country = T(t, "country_id");
        var now = Current(save);
        var pending = Pending(save);
        return CompetitionService.BuildCompetitionDefinitionIndex(save).Values
            .Where(d => T(d, "country_id") == country && AnnualTableService.MembersOf(d) == "") // mirrors copy another list
            .Select(d =>
            {
                var id = T(d, "id");
                var teams = now.GetValueOrDefault(id);
                return new Row(id, T(d, "name"), teams?.Count ?? 0, teams?.Contains(team) == true, pending.Contains(team + "|" + id));
            })
            .OrderBy(r => r.Name).ToList();
    }

    public static string Toggle(string leagueId)
    {
        if (!Settings.On("leagues")) return "Ative o \"Editor de competições\" na lista à esquerda.";
        if (Save is not { } save || HumanTeam(save) is not { } team) return "Nenhuma carreira offline carregada.";
        var pending = Pending(save);
        var entry = team + "|" + leagueId;
        if (pending.Remove(entry)) { save[Key] = pending; return "Inscrição cancelada."; }
        pending.Add(entry);
        save[Key] = pending;
        Log.Info($"league add pending: {entry}");
        return "Inscrito na próxima temporada. Salve o jogo para guardar.";
    }

    static string Scope(GDict d) => CompetitionValues.Text(d, "scope", "nacional"); // game default

    // Exclusive group: same country and scope, with a division level (one national division,
    // one estadual). Cups (level 0) are not exclusive.
    static bool SameGroup(GDict a, GDict b) =>
        T(a, "country_id") == T(b, "country_id") && Scope(a) == Scope(b) &&
        CompetitionValues.Int(a, "division_level") > 0 && CompetitionValues.Int(b, "division_level") > 0;

    internal static void Apply(SDict save, Dictionary<string, List<string>> next, Dictionary<string, GDict> defs)
    {
        var pending = Pending(save);
        if (pending.Count == 0 || !Human.Offline) return; // toggle gates marking only: a confirmed enrolment always applies
        var year = (save.TryGetValue("current_year", out var y) ? y.AsInt32() : 0) + 1; // not bumped yet
        foreach (var entry in pending.ToList())
        {
            var parts = entry.Split('|');
            if (parts.Length != 2) { pending.Remove(entry); continue; }
            var (team, league) = (parts[0], parts[1]);
            if (!Human.Team(team)) { pending.Remove(entry); continue; } // left that club
            if (!next.TryGetValue(league, out var list) || list.Count == 0 || !defs.TryGetValue(league, out var def) ||
                !CompetitionRecurrence.HeldIn(def, year))
            {
                Log.Info($"league add {entry}: not held next season, kept for later");
                continue;
            }
            pending.Remove(entry);
            if (list.Contains(team)) { Log.Info($"league add {entry}: already in"); continue; }

            // Swap only: a size change can fail the competition rules and the season change.
            var kicked = list.Where(id => !Human.Team(id)).OrderBy(Elo).FirstOrDefault();
            if (kicked == null) { Log.Info($"league add {entry}: only human clubs, skipped"); continue; }
            list[list.IndexOf(kicked)] = team;
            foreach (var (otherId, other) in next)
                if (otherId != league && other.Contains(team) && defs.TryGetValue(otherId, out var od) && SameGroup(def, od))
                {
                    other.Remove(team);
                    if (!other.Contains(kicked)) other.Add(kicked);
                    Log.Info($"league add {entry}: left {otherId}, {kicked} took the spot");
                }
            if (NationalCompetitionService.IsDivision(def))
                save["player_division_id"] = league;
            Log.Info($"league add {entry}: in, {kicked} out");
        }
        save[Key] = pending;
    }
}

// Runs once per season change, right after entry rules and national cups are resolved and
// before the fixtures are generated (SeasonService.GenerateNewSeason).
[HarmonyPatch(typeof(NationalCompetitionService), nameof(NationalCompetitionService.RefreshCupEntries))]
static class LeaguesSeasonChange
{
    static void Postfix(SDict save, Dictionary<string, List<string>> mappings, Dictionary<string, GDict> definitions) =>
        Leagues.Apply(save, mappings, definitions);
}
