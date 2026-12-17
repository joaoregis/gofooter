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
        BackupSaves();
        Settings.Load();
        var harmony = new Harmony("gofootmod");
        // Per class, so one broken target (e.g. after a game update) doesn't take the others down.
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(Entry).Assembly))
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e) { Log.Info($"ERROR patch {type.Name}: {e.GetBaseException().Message}"); }
        foreach (var m in harmony.GetPatchedMethods())
            Log.Info($"patched {m.DeclaringType?.Name}.{m.Name}");
        Menu.Create(gameManager);
    }

    // Toggles persist between sessions and patches can write into the career save, so snapshot
    // the saves on every launch, before any patch runs. Keeps the last 5 next to the saves folder.
    static void BackupSaves()
    {
        try
        {
            var user = ProjectSettings.GlobalizePath("user://");
            var saves = Path.Combine(user, "saves");
            if (!Directory.Exists(saves)) return;
            var root = Path.Combine(user, "gofootmod_backups");
            var dest = Path.Combine(root, DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dest);
            foreach (var f in Directory.GetFiles(saves))
                File.Copy(f, Path.Combine(dest, Path.GetFileName(f)));
            foreach (var old in Directory.GetDirectories(root).OrderByDescending(d => d).Skip(5))
                Directory.Delete(old, true);
            Log.Info($"saves backed up to {dest}");
        }
        catch (Exception e) { Log.Error(e); }
    }
}

// Sanity patch: proves Harmony works in this runtime. Shows up in gofootmod.log on every screen change.
[HarmonyPatch(typeof(GameManager), nameof(GameManager.ChangeState))]
static class LogStateChanges
{
    static void Postfix(GameManager.GameState newState) => Log.Info($"state -> {newState}");
}
