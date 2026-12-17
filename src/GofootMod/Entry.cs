using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Godot;
using HarmonyLib;

namespace GofootMod;

// Called by the 2 IL instructions the Patcher injects at the start of GameManager._Ready.
public static class Entry
{
    // Must not touch Harmony types: 0Harmony is only resolvable after HookHarmonyResolution.
    public static void Init(object gameManager)
    {
        try
        {
            HookHarmonyResolution();
            Boot((Node)gameManager);
        }
        catch (Exception e)
        {
            Log.Error(e); // never take the game down with us
        }
    }

    // Godot loads the game into an IsolatedComponentLoadContext, but MonoMod's runtime-generated
    // helper assembly resolves 0Harmony through the default context. If 0Harmony were listed in
    // deps.json, each context would load its own copy and MonoMod fails with a type mismatch.
    // So 0Harmony is deliberately NOT in deps.json: both contexts get this one copy instead.
    static void HookHarmonyResolution()
    {
        var alc = AssemblyLoadContext.GetLoadContext(typeof(Entry).Assembly)!;
        Assembly? harmony = null;
        Assembly? Resolve(AssemblyLoadContext _, AssemblyName name) =>
            name.Name == "0Harmony" ? harmony ??= alc.LoadFromAssemblyPath(Path.Combine(Log.Dir, "0Harmony.dll")) : null;
        alc.Resolving += Resolve;
        AssemblyLoadContext.Default.Resolving += Resolve;
        Log.Info($"init (game dir: {Log.Dir}, ALC: {alc.Name})");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Boot(Node gameManager)
    {
        Settings.Load();
        var harmony = new Harmony("gofootmod");
        harmony.PatchAll(typeof(Entry).Assembly);
        foreach (var m in harmony.GetPatchedMethods())
            Log.Info($"patched {m.DeclaringType?.Name}.{m.Name}");
        Menu.Create(gameManager);
    }
}

// Sanity patch: proves Harmony works in this runtime. Shows up in gofootmod.log on every screen change.
[HarmonyPatch(typeof(GameManager), nameof(GameManager.ChangeState))]
static class LogStateChanges
{
    static void Postfix(GameManager.GameState newState) => Log.Info($"state -> {newState}");
}
