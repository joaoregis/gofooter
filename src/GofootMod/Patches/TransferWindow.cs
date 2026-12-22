using HarmonyLib;

namespace GofootMod.Patches;

// Transfer window always open for deals involving the human team, the same rule the game
// applies when "transfer windows" is disabled in the career settings. The calendar, the
// window dates and NPC-to-NPC deals are untouched.
[HarmonyPatch(typeof(TransferWindowService), nameof(TransferWindowService.IsOpenFor))]
static class TransferWindow
{
    static void Postfix(string teamId, string otherTeamId, ref bool __result)
    {
        if (!__result && Settings.On("transferwindow") && (Human.Team(teamId) || Human.Team(otherTeamId))) __result = true;
    }
}

// NPC offers for, and answers to, the human team. Not inside the NPC market runs (monthly, and
// the idle-time WorkAhead), which use this as its "market open" switch for NPC-to-NPC deals too.
[HarmonyPatch(typeof(TransferWindowService), nameof(TransferWindowService.IsOpenForHuman))]
static class TransferWindowHuman
{
    [ThreadStatic] internal static bool InNpcMarket;

    static void Postfix(ref bool __result)
    {
        if (!__result && !InNpcMarket && Settings.On("transferwindow") && Human.Offline) __result = true;
    }
}

[HarmonyPatch(typeof(NpcTransferAIService), nameof(NpcTransferAIService.RunMonthly))]
static class TransferWindowNpcMarket
{
    static void Prefix() => TransferWindowHuman.InNpcMarket = true;
    static void Finalizer() => TransferWindowHuman.InNpcMarket = false;
}

[HarmonyPatch(typeof(NpcTransferAIService), nameof(NpcTransferAIService.WorkAhead))]
static class TransferWindowNpcAhead
{
    static void Prefix() => TransferWindowHuman.InNpcMarket = true;
    static void Finalizer() => TransferWindowHuman.InNpcMarket = false;
}
