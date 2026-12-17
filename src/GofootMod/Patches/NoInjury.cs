using HarmonyLib;

namespace GofootMod.Patches;

// The only place a match injury is rolled; returning null means "no injury this time".
[HarmonyPatch(typeof(PlayerInjuryService), nameof(PlayerInjuryService.TryCreateMatchInjury))]
static class NoInjury
{
    static bool Prefix(string teamId, ref MatchEngine.MatchEvent? __result)
    {
        if (!Settings.On("noinjury") || !Human.Team(teamId)) return true;
        __result = null;
        return false;
    }
}
