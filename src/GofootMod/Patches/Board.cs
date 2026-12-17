using HarmonyLib;

namespace GofootMod.Patches;

// Every board confidence change for a human coach passes through ApplyDifficulty:
// turn losses into gains, so confidence only goes up.
[HarmonyPatch(typeof(CoachConfidenceService), nameof(CoachConfidenceService.ApplyDifficulty))]
static class Board
{
    static void Postfix(SDict save, string coachId, ref double __result)
    {
        if (__result < 0 && Settings.On("board") && Human.Coach(save, coachId)) __result = -__result;
    }
}

[HarmonyPatch(typeof(CoachSupportService), nameof(CoachSupportService.GetBoardState), new[] { typeof(GDict) })]
static class BoardState
{
    static void Postfix(GDict team, ref CoachSupportState __result)
    {
        if (Settings.On("board") && Human.Team(team)) __result = CoachSupportState.Backing;
    }
}

// The board widget (CoachSupportView) reads this overload.
[HarmonyPatch(typeof(CoachSupportService), nameof(CoachSupportService.GetBoardState), new[] { typeof(SDict) })]
static class BoardStateDict
{
    static void Postfix(SDict team, ref CoachSupportState __result)
    {
        if (Settings.On("board") && Human.Team(team)) __result = CoachSupportState.Backing;
    }
}
