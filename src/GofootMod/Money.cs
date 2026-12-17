namespace GofootMod;

// "money" is an action (menu button), not a toggle: credits the human team through
// the game's own FinanceService, so the ledger and the balance UI stay consistent.
public static class Money
{
    public static string Add(long amount)
    {
        var save = SaveManager.Instance?.SaveData;
        if (save == null || !Human.Offline) return "Carregue uma carreira offline.";
        var id = save.TryGetValue("player_team_id", out var v) ? v.AsString() : "";
        if (!Human.Team(id) || !FinanceService.Credit(id, amount)) return "Não foi possível creditar.";
        Log.Info($"money +{amount} -> {id}");
        return $"Caixa: {FinanceService.GetBalance(id):N0}";
    }
}
