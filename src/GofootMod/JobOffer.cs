using System.Reflection;
using Godot;
using HarmonyLib;

namespace GofootMod;

// Job offer (F1, "Propostas" button): make any club offer the human coach its job.
// Uses the game's own "interest" offer, so the offer window, accept and reject are all the game's:
// accepting replaces the club's coach (if any) and leaves your current club, like a normal offer.
public static class JobOffer
{
    public record Club(string Id, string Name, string CountryId, string Country, int Rep, string Coach, bool Vacant);
    public record Comp(string Id, string Name, string CountryId, HashSet<string> Teams);

    static readonly MethodInfo Create = AccessTools.Method(typeof(CoachJobMarketService), "CreatePlayerOffer");
    static readonly MethodInfo ReadDate = AccessTools.Method(typeof(CoachJobMarketService), "ReadDate");

    static SDict? Save => Human.Offline ? SaveManager.Instance?.SaveData : null;
    static string T(System.Collections.Generic.IDictionary<string, Variant> d, string k) => CompetitionValues.Text(d, k);
    static string CoachId(SDict save) => CompetitionValues.Text(save, "player_coach_id");

    // Every club of the career, strongest first. Called when the menu opens.
    public static List<Club> Clubs()
    {
        if (Save is not { } save) return new();
        var countries = CompetitionValues.Array(save, "countries").Select(c => c.AsGodotDictionary<string, Variant>())
            .GroupBy(c => T(c, "id")).ToDictionary(g => g.Key, g => T(g.First(), "name"));
        var coaches = CoachIndex.Of(save);
        var mine = HumanCoachService.GetTeamIds(save);
        return TeamService.BuildIndex(save).Teams
            .Where(t => T(t, "id") != "" && !mine.Contains(T(t, "id")))
            .Select(t =>
            {
                var id = T(t, "id");
                var country = T(t, "country_id");
                var coach = T(t, "coach_id");
                return new Club(id, TeamService.GetName(t, id), country, countries.GetValueOrDefault(country, country),
                    (int)CompetitionValues.Double(t, "reputacao", 30),
                    coach != "" && coaches.TryGetValue(coach, out var c) ? T(c, "nome") : "",
                    coach == "");
            })
            .OrderByDescending(c => c.Rep).ThenBy(c => c.Name).ToList();
    }

    // Competitions with their current team lists, for the filter.
    public static List<Comp> Comps()
    {
        if (Save is not { } save) return new();
        var now = Leagues.Current(save);
        return CompetitionService.BuildCompetitionDefinitionIndex(save).Values
            .Where(d => now.TryGetValue(T(d, "id"), out var l) && l.Count > 0)
            .Select(d => new Comp(T(d, "id"), T(d, "name"), T(d, "country_id"), now[T(d, "id")].ToHashSet()))
            .OrderBy(c => c.Name).ToList();
    }

    public static string Send(string teamId)
    {
        if (Create == null || ReadDate == null) return "O jogo foi atualizado: proposta indisponível até o mod ser ajustado.";
        if (Save is not { } save || CompetitiveWorld.IsActive(save)) return "Só na carreira offline.";
        if (OpenModal() != null) return "Feche a janela de propostas do jogo antes.";
        var coachId = CoachId(save);
        if (!CoachIndex.TryGet(save, coachId, out var coach) || !CoachLifecycleService.IsActive(coach)) return "Técnico não encontrado.";
        if (!TeamService.TryGetTeam(save, teamId, out var team)) return "Clube não encontrado.";
        var origin = T(coach, "team_id");
        var rival = T(team, "coach_id");
        if (origin == teamId || rival == coachId) return "Você já treina esse clube.";
        if (rival != "" && HumanCoachService.IsHumanCoach(save, rival)) return "Esse clube é de outro técnico humano.";
        if (CoachBetrayalService.IsHiringBlocked(coach, teamId)) return CoachBetrayalService.HiringBlockedMessage;
        if (CoachJobMarketService.GetPendingPlayerOffers(save, coachId).Any(o => T(o, "team_id") == teamId))
            return "Esse clube já tem uma proposta esperando sua resposta.";

        Create.Invoke(null, new object[]
        {
            save, coachId, coach, team, CompetitionValues.Double(team, "reputacao", 30), 0,
            ReadDate.Invoke(null, new object[] { save })!, rival, origin, "interest",
        });
        Log.Info($"job offer {teamId} -> {coachId} (replacing '{rival}', leaving '{origin}')");
        ShowNow();
        return $"Proposta do {TeamService.GetName(team, teamId)} criada. Feche o F1 para responder (ou ela aparece ao avançar). Salve o jogo se quiser guardá-la.";
    }

    // The dashboard shows pending offers on its own when you advance; open the window now if it's on screen.
    static void ShowNow()
    {
        if (Engine.GetMainLoop() is SceneTree tree && Find(tree.Root) is { } d) d.CallDeferred("ShowJobOffersIfNeeded");
    }

    static readonly FieldInfo? Modal = AccessTools.Field(typeof(Dashboard), "_jobOfferModal");

    // The game's offer window, if open: it was filled with the old list, and closing it rejects every pending offer.
    static object? OpenModal() =>
        Engine.GetMainLoop() is SceneTree tree && Find(tree.Root) is { } d && Modal?.GetValue(d) is GodotObject m && GodotObject.IsInstanceValid(m) ? m : null;

    // Accent-insensitive search ("gremio" finds "Grêmio") without relying on ICU.
    public static string Fold(string s)
    {
        const string from = "áàâãäéèêëíìîïóòôõöúùûüçñ", to = "aaaaaeeeeiiiiooooouuuucn";
        var a = s.ToLowerInvariant().ToCharArray();
        for (int i = 0; i < a.Length; i++) { int k = from.IndexOf(a[i]); if (k >= 0) a[i] = to[k]; }
        return new string(a);
    }

    static Node? Find(Node n)
    {
        if (n is Dashboard) return n;
        foreach (var c in n.GetChildren()) if (Find(c) is { } f) return f;
        return null;
    }
}
