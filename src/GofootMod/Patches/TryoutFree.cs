using HarmonyLib;

namespace GofootMod.Patches;

[HarmonyPatch(typeof(JuniorService), nameof(JuniorService.CalculateTryoutBaseCost))]
static class TryoutFree
{
    static void Postfix(GDict team, ref long __result)
    {
        if (Settings.On("tryoutfree") && Human.Team(team)) __result = 0;
    }
}
