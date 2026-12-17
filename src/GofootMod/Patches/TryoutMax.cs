using HarmonyLib;

namespace GofootMod.Patches;

// Only tryouts call this (paid and the yearly one). RollTalent keeps the best of N rolls and stops at 5 stars,
// so a huge N means every candidate is a 5-star (worst case ~700 rolls in practice).
[HarmonyPatch(typeof(AcademyService), nameof(AcademyService.RollTryoutTalentRolls))]
static class TryoutMax
{
    static void Postfix(GDict team, ref int __result)
    {
        if (Settings.On("tryoutmax") && Human.Team(team)) __result = 100_000;
    }
}
