namespace GofootMod;

// F1 squad tools: release a senior player for free and set a junior's development (0-100).
// Release goes through the game's own intent (same path as "Liberar de graça" in the sale screen).
public static class Squad
{
    public record Entry(string Id, string Pos, string Name, int Age, int Num); // Num: OVER (senior) or development % (junior)

    static GDict? Team()
    {
        var save = Human.Offline ? SaveManager.Instance?.SaveData : null;
        if (save == null || !save.TryGetValue("player_team_id", out var id)) return null;
        return Human.Team(id.AsString()) && SaveManager.Instance!.TryGetTeamData(id.AsString(), out var team) ? team : null;
    }

    static string S(GDict d, string k) => d.TryGetValue(k, out var v) ? v.AsString() : "";
    static int I(GDict d, string k) => d.TryGetValue(k, out var v) ? v.AsInt32() : 0;

    public static List<Entry> Players() => Team() is { } t
        ? PlayerService.GetRoster(t).Select(p => new Entry(PlayerService.GetPlayerKey(p),
            S(p, "posicao"), S(p, "nome") + (Expired(p) ? " (contrato vencido)" : ""), I(p, "idade"), I(p, "OVER"))).ToList()
        : new();

    public static List<Entry> Juniors() => Team() is { } t && t.TryGetValue("juniores", out var j)
        ? j.AsGodotArray<GDict>().Select(x => new Entry(JuniorService.GetJuniorId(x),
            S(x, "posicao"), S(x, "nome"), I(x, "idade"), I(x, "desenvolvimento"))).ToList()
        : new();

    static bool Expired(GDict p) => !PlayerContractService.IsPending(p) && PlayerContractService.Flag(p, "contract_unavailable");

    public static string Release(string playerId)
    {
        if (Team() is not { } t) return "Nenhuma carreira offline carregada.";
        var from = S(t, "id");
        if (PlayerService.TryFindInTeam(t, playerId, out var player, out _) && Expired(player))
            return ReleaseExpired(t, player);
        if (!TransferService.TryFindFreeTransferDestination(playerId, from, out var dest, out var destName))
        {
            Log.Info($"release {playerId}: no destination");
            return "Nenhum clube aceita agora (janela fechada, empréstimo ou recusa recente).";
        }
        var r = GameIntents.SubmitAsync(new ReleasePlayerFreeIntent(playerId, dest)).Result;
        Log.Info($"release {playerId} -> {dest}: {r.Ok}");
        return r.Ok ? $"Dispensado para {destName}. Reabra o elenco para ver." : "Não foi possível: " + r.Message;
    }

    // Expired contract: the game only lets him go when some club needs him (checked monthly).
    // Do the game's "don't renew" step, then hand him to the first club that can pay him, now.
    static string ReleaseExpired(GDict team, GDict player)
    {
        var save = SaveManager.Instance!.SaveData;
        var id = PlayerService.GetPlayerKey(player);
        var decline = GameIntents.SubmitAsync(new DeclineContractRenewalIntent(id)).Result;
        var from = S(team, "id");
        var candidates = TeamService.BuildIndex(save).Teams
            .Where(c => S(c, "id") != from && !HumanCoachService.IsHumanTeam(save, S(c, "id")))
            .OrderByDescending(c => TransferMarketFitService.NeedsPlayer(c, player.ToDictionary(kv => kv.Key, kv => kv.Value)));
        foreach (var to in candidates)
            if (TransferService.ExecuteExpiredTransfer(save, team, to, player))
            {
                Log.Info($"release expired {id} -> {S(to, "id")}");
                return $"Contrato encerrado, foi para {S(to, "nome")}. Reabra o elenco para ver.";
            }
        Log.Info($"release expired {id}: no club (decline ok={decline.Ok} {decline.Message})");
        return TransferWindowService.IsOpenFor(save, from)
            ? "Nenhum clube aceitou agora; o jogo tenta de novo amanhã."
            : "Janela fechada: ligue \"Janela de transferências sempre aberta\" e tente de novo.";
    }

    public static string SetDevelopment(string juniorId, int value)
    {
        if (Team() is not { } t || !t.TryGetValue("juniores", out var j)) return "Nenhuma carreira offline carregada.";
        var junior = j.AsGodotArray<GDict>().FirstOrDefault(x => JuniorService.GetJuniorId(x) == juniorId);
        if (junior == null) return "Júnior não encontrado.";
        junior["desenvolvimento"] = Math.Clamp(value, 0, 100);
        JuniorService.EnsureJuniorDefaults(junior, S(t, "id")); // recomputes salary/value from development
        Log.Info($"junior {juniorId} desenvolvimento = {value}");
        return $"Evolução = {value}%." + (value >= 100 ? " Com 100% o jogo avisa que ele está pronto para subir ao profissional." : "") + " Reabra a tela de juniores para ver.";
    }
}
