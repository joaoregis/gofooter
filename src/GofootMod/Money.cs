namespace GofootMod;

// "money" is an action (menu button), not a toggle: credits the human team through
// the game's own FinanceService, so the ledger and the balance UI stay consistent.
public static class Money
{
    // amount is in the career's display currency (R$, ...); the game stores euros.
    public static string Add(long amount)
    {
        var save = SaveManager.Instance?.SaveData;
        if (save == null || !Human.Offline) return "Carregue uma carreira offline.";
        var id = save.TryGetValue("player_team_id", out var v) ? v.AsString() : "";
        var euros = MoneyFormatter.ToEuroAmount(amount);
        if (!Human.Team(id) || !FinanceService.Credit(id, euros)) return "Não foi possível creditar.";
        Log.Info($"money +{amount} display ({euros} EUR) -> {id}");
        return $"Caixa: {MoneyFormatter.Format(FinanceService.GetBalance(id))}";
    }
}
