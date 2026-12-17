using HarmonyLib;

namespace GofootMod.Patches;

// Pins the "fase" (0-100) of every senior player of the human team to the chosen bucket.
// It is stored per player, so it is rewritten after the two daily/match updates that move it
// (and right away when the choice changes), plus after message events and contract renewals.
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
        int v = Values[mode];
        string date = save.TryGetValue("current_date", out var d) ? d.AsString() : "";
        foreach (var id in HumanCoachService.GetTeamIds(save))
            if (SaveManager.Instance.TryGetTeamData(id, out var team))
                foreach (var p in PlayerService.GetRoster(team))
                {
                    if (PlayerService.EnsurePhase(p) == v) continue;
                    // Same as every game writer of "fase": refresh the market value and record
                    // the change, so value and phase history stay consistent.
                    var before = PlayerMetricHistory.Capture(p);
                    p["fase"] = v;
                    p["valor"] = PlayerValueService.CalculateValueFromDict(p);
                    if (date != "") PlayerMetricHistory.Record(p, date, before);
                }
    }

    [HarmonyPatch(typeof(PlayerDailyTickService), nameof(PlayerDailyTickService.Apply))]
    static class Daily { static void Postfix(SDict saveData) => Pin(saveData); }

    [HarmonyPatch(typeof(PlayerPhaseValueService), nameof(PlayerPhaseValueService.Apply))]
    static class AfterMatch { static void Postfix(SDict saveData) => Pin(saveData); }

    // Message events (homesick, star rift, ...) nudge "fase" between the daily ticks.
    [HarmonyPatch(typeof(MessageTriggerService), "ApplyPhase")]
    static class AfterEvent { static void Postfix(SDict saveData) => Pin(saveData); }

    // Contract renewals (+3) run after the daily tick.
    [HarmonyPatch(typeof(PlayerContractService), nameof(PlayerContractService.Process))]
    static class AfterContracts { static void Postfix(SDict save) => Pin(save); }
}
