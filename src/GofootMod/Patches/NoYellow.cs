using HarmonyLib;

namespace GofootMod.Patches;

// The fouler belongs to the defending side; chance 0 means the foul never draws a yellow.
[HarmonyPatch(typeof(MatchEngine), "CalcYellowChance")]
static class NoYellow
{
    static void Postfix(MatchEngine.LiveMatch lm, ref float __result)
    {
        if (Settings.On("noyellow") && Human.Team(lm.DefendTeamId)) __result = 0f;
    }
}
