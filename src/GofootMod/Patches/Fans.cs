using HarmonyLib;

namespace GofootMod.Patches;

// The human team's fans always read as "Backing" (stored state may drift slightly via RegisterFanResult).
[HarmonyPatch(typeof(CoachSupportService), nameof(CoachSupportService.GetFanState), new[] { typeof(GDict) })]
static class Fans
{
    static void Postfix(GDict team, ref CoachSupportState __result)
    {
        if (Settings.On("fans") && Human.Team(team)) __result = CoachSupportState.Backing;
    }
}

[HarmonyPatch(typeof(CoachSupportService), nameof(CoachSupportService.GetFanState), new[] { typeof(SDict) })]
static class FansDict
{
    static void Postfix(SDict team, ref CoachSupportState __result)
    {
        if (Settings.On("fans") && Human.Team(team)) __result = CoachSupportState.Backing;
    }
}
