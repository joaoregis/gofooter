using HarmonyLib;

namespace GofootMod.Patches;

// Display-only: talent is never hidden, for any player (scouting other teams is the point).
[HarmonyPatch(typeof(CareerDifficulty), nameof(CareerDifficulty.IsTalentHidden))]
static class ShowTalent
{
    static void Postfix(ref bool __result)
    {
        if (Settings.On("showtalent") && Human.Offline) __result = false;
    }
}
