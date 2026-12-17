using HarmonyLib;

namespace GofootMod.Patches;

// The game's own "difficulty 0" switch: checked before a dismissal is queued and before it runs.
[HarmonyPatch(typeof(CoachConfidenceService), nameof(CoachConfidenceService.IsDismissalDisabled))]
static class NoFire
{
    static void Postfix(SDict save, string coachId, ref bool __result)
    {
        if (Settings.On("nofire") && Human.Coach(save, coachId)) __result = true;
    }
}
