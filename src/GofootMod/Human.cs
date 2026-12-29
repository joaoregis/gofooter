global using GDict = Godot.Collections.Dictionary<string, Godot.Variant>;
global using SDict = System.Collections.Generic.Dictionary<string, Godot.Variant>;
using GofootLoader;

namespace GofootMod;

public static class Human
{
    public static bool Team(string? teamId) => Career.IsHumanClub(teamId);
    public static bool Team(GDict? team) => team != null && team.TryGetValue("id", out var id) && Team(id.AsString());
    public static bool Team(SDict? team) => team != null && team.TryGetValue("id", out var id) && Team(id.AsString());

    public static bool Coach(SDict? save, string coachId) =>
        save != null && HumanCoachService.IsHumanCoach(save, coachId);

    // ponytail: scans the human rosters per call; fine for a monthly update.
    public static bool OwnsPlayer(GDict player)
    {
        var key = PlayerService.GetPlayerKey(player);
        return Career.HumanClubs.Any(club => club.Players.Any(p => p.Id == key));
    }
}
