using HarmonyLib;

namespace GofootMod.Patches;

// Pins the "fase" (0-100) of every senior player of the human team to the chosen bucket.
// It is stored per player, so it is rewritten after the two daily/match updates that move it
// (and right away when the choice changes). Events in between are overwritten the next day.
public static class Phase
{
    public static readonly string[] Labels = { "Fase normal", "Fase: Excelente", "Fase: Muito boa", "Fase: OK", "Fase: Ruim", "Fase: Muito ruim" };
    static readonly int[] Values = { -1, 100, 70, 50, 30, 0 }; // game buckets: >=80, >=60, >=40, >=20, <20

    public static int Mode
    {
        get { for (int i = 1; i < Values.Length; i++) if (Settings.On($"phase_{i}")) return i; return 0; }
    }

    public static void SetMode(int mode)
    {
        for (int i = 1; i < Values.Length; i++) Settings.Set($"phase_{i}", i == mode);
        Pin(SaveManager.Instance?.SaveData);
    }

    public static void Pin(SDict? save)
    {
        int mode = Mode;
        if (mode == 0 || save == null || !Human.Offline) return;
        foreach (var id in HumanCoachService.GetTeamIds(save))
            if (SaveManager.Instance.TryGetTeamData(id, out var team))
                foreach (var p in PlayerService.GetRoster(team)) p["fase"] = Values[mode];
    }

    [HarmonyPatch(typeof(PlayerDailyTickService), nameof(PlayerDailyTickService.Apply))]
    static class Daily { static void Postfix(SDict saveData) => Pin(saveData); }

    [HarmonyPatch(typeof(PlayerPhaseValueService), nameof(PlayerPhaseValueService.Apply))]
    static class AfterMatch { static void Postfix(SDict saveData) => Pin(saveData); }
}
