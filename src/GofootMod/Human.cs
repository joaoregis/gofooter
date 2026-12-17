global using GDict = Godot.Collections.Dictionary<string, Godot.Variant>;
global using SDict = System.Collections.Generic.Dictionary<string, Godot.Variant>;
using Godot;

namespace GofootMod;

// "Is this the human side of an offline career?" Shared by every patch.
public static class Human
{
    public static bool Offline => !GameSession.IsOnline;

    static SDict? Save => Offline ? SaveManager.Instance?.SaveData : null;

    public static bool Team(string? teamId) =>
        !string.IsNullOrEmpty(teamId) && Save is { } s && HumanCoachService.IsHumanTeam(s, teamId);

    public static bool Team(GDict? team) =>
        team != null && team.TryGetValue("id", out var id) && Team(id.AsString());

    public static bool Team(SDict? team) =>
        team != null && team.TryGetValue("id", out var id) && Team(id.AsString());

    public static bool Coach(SDict? save, string coachId) =>
        Offline && save != null && HumanCoachService.IsHumanCoach(save, coachId);

    // ponytail: scans the human rosters per call; fine for a monthly update.
    public static bool OwnsPlayer(GDict player)
    {
        if (Save is not { } s) return false;
        var key = PlayerService.GetPlayerKey(player);
        foreach (var id in HumanCoachService.GetTeamIds(s))
            if (SaveManager.Instance.TryGetTeamData(id, out var team) &&
                PlayerService.GetRoster(team).Any(p => PlayerService.GetPlayerKey(p) == key))
                return true;
        return false;
    }
}
