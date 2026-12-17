using HarmonyLib;

namespace GofootMod.Patches;

// Steers every goal of the human side's matches towards the chosen result.
// Open play, headers and free kicks are steered in ProcessShotOutcome; penalties (in-match
// and shootout) in PenaltyAttemptService.Resolve. ShotOutcome is a private enum, so it is
// handled as its underlying int (Goal = 0, Save = 1, Miss = 3).
public static class MatchResult
{
    public static readonly string[] Labels = { "Resultado normal", "Sempre vencer", "Sempre empatar", "Sempre perder" };
    static readonly string[] Ids = { "", "result_win", "result_draw", "result_lose" };

    public static int Mode => Settings.On("result_win") ? 1 : Settings.On("result_draw") ? 2 : Settings.On("result_lose") ? 3 : 0;

    public static void SetMode(int mode)
    {
        for (int i = 1; i < Ids.Length; i++) Settings.Set(Ids[i], i == mode);
    }

    // Should the attacking side score? `natural` is what the engine rolled.
    // ponytail: a 0-0 needs one human shot to win (or one opponent shot to lose); a match
    // with no shot at all stays 0-0.
    public static bool Goal(MatchEngine.LiveMatch lm, bool attackHome, bool natural)
    {
        int mode = Mode;
        if (mode == 0) return natural;
        bool homeHuman = Human.Team(lm.HomeTeamId), awayHuman = Human.Team(lm.AwayTeamId);
        if (homeHuman == awayHuman) return natural; // no human side, or human vs human
        int att = attackHome ? lm.HomeScore : lm.AwayScore;
        int def = attackHome ? lm.AwayScore : lm.HomeScore;
        bool humanAttacks = attackHome == homeHuman;
        if (mode == 2) // draw: the trailing side equalizes, the leader can't extend, late goals stop
            return att < def || (att == def && natural && lm.CurrentMinute < 70);
        bool attackerShouldWin = (mode == 1) == humanAttacks;
        return attackerShouldWin ? natural || att <= def : natural && att + 1 < def;
    }

    [ThreadStatic] static MatchEngine.MatchPlayer? _shooter;
    [ThreadStatic] static int _outcome;

    [HarmonyPatch(typeof(MatchEngine), "ProcessShotOutcome")]
    static class Shot
    {
        static void Prefix(MatchEngine.LiveMatch lm, ref int outcome, MatchEngine.MatchPlayer shooter, MatchEngine.MatchPlayer goalkeeper, ref MatchEngine.MatchPlayer blocker, string detail)
        {
            _shooter = null;
            if (detail == "penalty") return; // already decided in PenaltyAttemptService.Resolve
            bool natural = outcome == 0;
            bool goal = Goal(lm, lm.AttackIsHome, natural);
            if (goal == natural) return;
            outcome = goal ? 0 : goalkeeper != null ? 1 : 3;
            if (goal) blocker = null!;
            _shooter = shooter;  // so the narration that follows tells the same story
            _outcome = outcome;
        }
    }

    [HarmonyPatch(typeof(MatchEngine), "BuildShotNarrationSnapshot")]
    static class Narration
    {
        static void Prefix(ref int outcome, MatchEngine.MatchPlayer shooter)
        {
            if (_shooter == null || !ReferenceEquals(shooter, _shooter)) return;
            outcome = _outcome;
            _shooter = null;
        }
    }

    // Penalties (in-match and shootout) are decided at their single source, so the kick, the
    // stats, the sound and the result screen all see the same outcome.
    [ThreadStatic] static MatchEngine.LiveMatch? _penMatch;
    [ThreadStatic] static bool _penHome, _penShootout;

    [HarmonyPatch(typeof(MatchEngine), nameof(MatchEngine.ResolvePenalty))]
    static class InMatchPenalty
    {
        static void Prefix(MatchEngine.LiveMatch lm, MatchEngine.MatchEvent penaltyEvent)
        {
            _penMatch = lm; _penHome = penaltyEvent?.IsHome ?? false; _penShootout = false;
        }
        static void Finalizer() => _penMatch = null;
    }

    [HarmonyPatch(typeof(PenaltyShootout), nameof(PenaltyShootout.TakeKick))]
    static class Shootout
    {
        static void Prefix(PenaltyShootout __instance)
        {
            _penMatch = __instance.Match; _penHome = __instance.NextIsHome; _penShootout = true;
        }
        static void Finalizer() => _penMatch = null;
    }

    [HarmonyPatch(typeof(PenaltyAttemptService), nameof(PenaltyAttemptService.Resolve))]
    static class Penalty
    {
        static void Postfix(ref string __result)
        {
            if (_penMatch is not { } lm) return;
            bool natural = __result == "goal", goal;
            if (!_penShootout) goal = Goal(lm, _penHome, natural);
            else
            {
                int mode = Mode; // a shootout can't end in a draw
                bool homeHuman = Human.Team(lm.HomeTeamId), awayHuman = Human.Team(lm.AwayTeamId);
                if ((mode != 1 && mode != 3) || homeHuman == awayHuman) return;
                goal = (mode == 1) == (_penHome == homeHuman);
            }
            if (goal != natural) __result = goal ? "goal" : "miss";
        }
    }
}
