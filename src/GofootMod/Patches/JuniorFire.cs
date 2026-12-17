using HarmonyLib;

namespace GofootMod.Patches;

// Junior "momento" (the fire icon, -3..+3) multiplies development after each human match
// (JuniorProgressService.ApplyHumanMatch -> GetMultiplier). Max fire = +3 = 1.9x.
// While the toggle is on: every junior's gain uses the max multiplier (also in the Base stage,
// where the game keeps momentum at 0), and healthy juniors show +3.
[HarmonyPatch(typeof(JuniorProgressService), nameof(JuniorProgressService.ApplyHumanMatch))]
static class JuniorFire
{
    [ThreadStatic] internal static bool Active;

    static void Prefix(GDict team) => Active = Settings.On("juniorfire") && Human.Team(team);

    static void Postfix(GDict team)
    {
        if (!Active || !team.TryGetValue("juniores", out var j)) return;
        foreach (var v in j.AsGodotArray())
        {
            var junior = v.AsGodotDictionary<string, Godot.Variant>();
            if (CompetitionValues.Int(junior, "injury_days_remaining") <= 0) junior["momento"] = JuniorProgressService.MaxMomentum;
        }
    }

    static void Finalizer() => Active = false;

    // GetMultiplier is tiny and could be inlined, so swap the call in IL instead of patching it.
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
    {
        var target = AccessTools.Method(typeof(JuniorProgressService), nameof(JuniorProgressService.GetMultiplier));
        int hits = 0;
        foreach (var c in code)
        {
            if (c.Calls(target)) { c.operand = AccessTools.Method(typeof(JuniorFire), nameof(Mult)); hits++; }
            yield return c;
        }
        if (hits != 1) Log.Info($"ERROR juniorfire: expected 1 GetMultiplier call, found {hits}");
    }

    static float Mult(int momentum) =>
        Active ? 1f + 0.3f * JuniorProgressService.MaxMomentum : JuniorProgressService.GetMultiplier(momentum);
}

// What the junior screen (JunioresModal) and UpdateMomentum read: show +3 right away,
// without waiting for the next match to write "momento".
[HarmonyPatch(typeof(JuniorProgressService), nameof(JuniorProgressService.GetMomentum))]
static class JuniorFireDisplay
{
    static void Postfix(IDictionary<string, Godot.Variant> junior, ref int __result)
    {
        if (__result < JuniorProgressService.MaxMomentum && Settings.On("juniorfire")
            && CompetitionValues.Int(junior, "injury_days_remaining") <= 0
            && junior.TryGetValue("team_id", out var t) && Human.Team(t.AsString()))
            __result = JuniorProgressService.MaxMomentum;
    }
}
