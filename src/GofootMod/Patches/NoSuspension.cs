using HarmonyLib;

namespace GofootMod.Patches;

// Skips recording the human side's cards in the competition discipline table, so yellows
// never accumulate and reds never become suspensions. Existing suspensions run out normally.
[HarmonyPatch(typeof(PlayerDisciplineService), "ApplyTeamMatch")]
static class NoSuspension
{
    static bool Prefix(MatchSquads.Squad squad) =>
        !(Settings.On("nosuspension") && squad != null && Human.Team(squad.TeamId));
}
