using HarmonyLib;

namespace GofootMod.Patches;

// After each simulated minute, refill the human side to 100. The roster gets the match
// energy afterwards (PlayerEnergyService.ApplyMatchEnergyToTeam), so it stays at 100 too.
[HarmonyPatch(typeof(MatchEngine), "ApplyLiveMinuteEnergy", new[] { typeof(MatchEngine.LiveMatch), typeof(float) })]
static class Energy
{
    static void Postfix(MatchEngine.LiveMatch lm)
    {
        if (!Settings.On("energy")) return;
        if (Human.Team(lm.HomeTeamId)) Refill(lm.HomePlayers, lm.HomeStartersRaw);
        if (Human.Team(lm.AwayTeamId)) Refill(lm.AwayPlayers, lm.AwayStartersRaw);
    }

    static void Refill(List<MatchEngine.MatchPlayer> players, List<SDict> raw)
    {
        for (int i = 0; i < players.Count; i++)
        {
            var p = players[i];
            if (p.Injured) continue;
            p.EnergyExact = 100f;
            p.Energy = 100;
            if (raw != null && i < raw.Count && raw[i] != null) raw[i]["energia"] = 100;
        }
    }
}
