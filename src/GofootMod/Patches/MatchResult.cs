using System.Reflection.Emit;
using HarmonyLib;

namespace GofootMod.Patches;

// Steers every goal of the human side's matches towards the chosen result.
// Open play, headers and free kicks are steered in ProcessShotOutcome; penalties (in-match
// and shootout) in PenaltyAttemptService.Resolve. ShotOutcome is a private enum, so it is
// handled as its underlying int (Goal = 0, Save = 1, Miss = 3).
public static class MatchResult
{
    public static readonly string[] Labels = { "Resultado normal", "Sempre vencer", "Sempre empatar", "Sempre perder", "Placar fixo" };
    static readonly string[] Ids = { "", "result_win", "result_draw", "result_lose", "result_fixed" };

    public static int Mode => Settings.On("result_win") ? 1 : Settings.On("result_draw") ? 2 : Settings.On("result_lose") ? 3 : Settings.On("result_fixed") ? 4 : 0;

    // Fixed score (mode 4), from the human side's point of view, at the end of normal time.
    public static int For => Settings.Num("result_for", 1);
    public static int Against => Settings.Num("result_against", 0);

    // Goals a side should have by `minute` to reach `target`, spread over the match (all by 80'; ResolveAction gets ClockMinute + 1).
    static int Due(int target, int minute) => target * Math.Min(minute, 80) / 80;

    public static void SetMode(int mode)
    {
        for (int i = 1; i < Ids.Length; i++) Settings.Set(Ids[i], i == mode);
    }

    // Should the attacking side score? `natural` is what the engine rolled.
    public static bool Goal(MatchEngine.LiveMatch lm, bool attackHome, bool natural)
    {
        int mode = Mode;
        if (mode == 0) return natural;
        bool homeHuman = Human.Team(lm.HomeTeamId), awayHuman = Human.Team(lm.AwayTeamId);
        if (homeHuman == awayHuman) return natural; // no human side, or human vs human
        int att = attackHome ? lm.HomeScore : lm.AwayScore;
        int def = attackHome ? lm.AwayScore : lm.HomeScore;
        bool humanAttacks = attackHome == homeHuman;
        if (mode == 4) // fixed: score until the target, forcing it when behind schedule; never past it
        {
            int target = humanAttacks ? For : Against;
            return att < target && (natural || att < Due(target, lm.ClockMinute + 1));
        }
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

    // From minute 85 (any minute for a fixed score that is behind schedule), while the result isn't there yet, hand the ball to the side that must
    // score, in the attacking third, and make its next action a shot (Goal() then scores it).
    // ActionType is a private enum: Shot = 5.
    [ThreadStatic] static bool _forceShot;

    [HarmonyPatch(typeof(MatchEngine), "ResolveAction")]
    static class LateChance
    {
        static void Prefix(MatchEngine.LiveMatch lm, int minute)
        {
            _forceShot = false;
            int mode = Mode;
            if (mode == 0 || (mode != 4 && minute < 85)) return;
            bool homeHuman = Human.Team(lm.HomeTeamId);
            if (homeHuman == Human.Team(lm.AwayTeamId)) return;
            int h = homeHuman ? lm.HomeScore : lm.AwayScore, o = homeHuman ? lm.AwayScore : lm.HomeScore;
            bool? humanScores = mode == 4 ? (h < Due(For, minute) ? true : o < Due(Against, minute) ? false : null)
                              : mode == 1 ? (h <= o ? true : null)
                              : mode == 3 ? (o <= h ? false : null)
                              : h < o ? true : o < h ? false : null;
            if (humanScores is not bool hs) return;
            bool homeAttacks = hs == homeHuman;
            if (lm.Ball.IsHomePossession != homeAttacks)
            {
                lm.Ball.IsHomePossession = homeAttacks;
                lm.Ball.CarrierIndex = -1; // ResolveAction picks a carrier from the new side
            }
            lm.Ball.Zone = MatchEngine.FieldZone.Attack;
            _forceShot = true;
        }

        // Harmony can't type a __result of private ActionType, so wrap the call in IL instead:
        // ChooseAction(...) -> Override(ChooseAction(...)).
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
        {
            var choose = AccessTools.Method(typeof(MatchEngine), "ChooseAction");
            int hits = 0;
            foreach (var c in code)
            {
                yield return c;
                if (c.Calls(choose)) { hits++; yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(LateChance), nameof(Override))); }
            }
            if (hits != 1) Log.Info($"ERROR result: expected 1 ChooseAction call in ResolveAction, found {hits}");
        }

        static int Override(int action)
        {
            if (!_forceShot) return action;
            _forceShot = false;
            return 5;
        }
    }
}
