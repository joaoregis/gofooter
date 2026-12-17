using HarmonyLib;

namespace GofootMod.Patches;

// Every credit goes through ApplyCredit; double the sponsorship ones (retainer, match, cashback, stadium naming rights).
[HarmonyPatch(typeof(FinanceService), "ApplyCredit")]
static class Sponsor2x
{
    static void Prefix(GDict team, ref long amount, FinanceCategory category)
    {
        if (Settings.On("sponsor2x") && category == FinanceCategory.Sponsorship && amount > 0 && !Money.Injecting && Human.Team(team))
            amount *= 2;
    }
}
