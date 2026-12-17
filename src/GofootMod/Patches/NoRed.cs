using HarmonyLib;

namespace GofootMod.Patches;

// No direct red...
[HarmonyPatch(typeof(MatchEngine), "CalcDirectRedChance")]
static class NoRed
{
    static void Postfix(MatchEngine.LiveMatch lm, ref float __result)
    {
        if (Settings.On("nored") && Human.Team(lm.DefendTeamId)) __result = 0f;
    }
}

// ...and no second yellow (which is a red).
[HarmonyPatch(typeof(MatchEngine), "CalcYellowChance")]
static class NoSecondYellow
{
    static void Postfix(MatchEngine.LiveMatch lm, MatchEngine.MatchPlayer fouler, ref float __result)
    {
        if (Settings.On("nored") && fouler.HasYellowCard && Human.Team(lm.DefendTeamId)) __result = 0f;
    }
}
