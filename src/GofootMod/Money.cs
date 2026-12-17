namespace GofootMod;

// "money" is an action (menu button), not a toggle: credits the human team through
// the game's own FinanceService, so the ledger and the balance UI stay consistent.
public static class Money
{
    // Income categories the finance summary breaks down (FinanceService.GetFinanceKey).
    public static readonly (string Label, FinanceCategory Category)[] Categories =
    {
        ("Outras receitas", FinanceCategory.OtherIncome),
        ("Venda de jogadores", FinanceCategory.PlayerSales),
        ("Patrocínio", FinanceCategory.Sponsorship),
        ("Cotas de TV", FinanceCategory.TvRights),
        ("Ingressos", FinanceCategory.Tickets),
        ("Prêmios", FinanceCategory.Prizes),
        ("Investimentos", FinanceCategory.InvestmentReturns),
    };

    // Set while crediting, so Sponsor2x doesn't double an injected "Patrocínio".
    [ThreadStatic] public static bool Injecting;

    // amount is in the career's display currency (R$, ...); the game stores euros.
    public static string Add(long amount, FinanceCategory category)
    {
        var save = SaveManager.Instance?.SaveData;
        if (save == null || !Human.Offline) return "Carregue uma carreira offline.";
        var id = save.TryGetValue("player_team_id", out var v) ? v.AsString() : "";
        var euros = MoneyFormatter.ToEuroAmount(amount);
        bool ok;
        Injecting = true;
        try { ok = Human.Team(id) && FinanceService.Credit(id, euros, category); }
        finally { Injecting = false; }
        if (!ok) return "Não foi possível creditar.";
        Log.Info($"money +{amount} display ({euros} EUR, {category}) -> {id}");
        return $"Caixa: {MoneyFormatter.Format(FinanceService.GetBalance(id))}";
    }
}
