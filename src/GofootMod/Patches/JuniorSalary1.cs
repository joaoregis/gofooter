using HarmonyLib;

namespace GofootMod.Patches;

// Junior payroll counts each junior as 1 per month. Their "salario" field is untouched.
[HarmonyPatch(typeof(JuniorService), nameof(JuniorService.CalculateMonthlyJuniorPayroll))]
static class JuniorSalary1
{
    static void Postfix(GDict team, ref long __result)
    {
        if (!Settings.On("juniorsalary1") || !Human.Team(team)) return;
        __result = team.TryGetValue("juniores", out var j) ? Math.Min(__result, j.AsGodotArray().Count) : 0;
    }
}
