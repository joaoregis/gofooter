using HarmonyLib;

namespace GofootMod.Patches;

// Payroll counts each senior player as 1 per period. Contracts ("salario") are untouched.
[HarmonyPatch(typeof(PayrollService), "SumSalaryArray", new[] { typeof(GDict), typeof(string) })]
static class Salary1
{
    static void Postfix(GDict data, string key, ref long __result)
    {
        if (!Settings.On("salary1") || key != "jogadores" || !Human.Team(data)) return;
        __result = Math.Min(__result, PlayerService.GetRoster(data).Count);
    }
}

// Signings, sales and renewals record a prorated adjustment from the real "salario";
// skip it so a mid-period move doesn't charge the real salary.
[HarmonyPatch(typeof(PayrollService), nameof(PayrollService.RecordSalaryChange))]
static class Salary1Adjustment
{
    static bool Prefix(GDict team) => !(Settings.On("salary1") && Human.Team(team));
}
