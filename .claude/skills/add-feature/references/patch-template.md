# Patch template and runtime rules

## Template (`src/GofootMod/Patches/<Id>.cs`)

```csharp
using HarmonyLib;

namespace GofootMod.Patches;

[HarmonyPatch(typeof(TargetClass), "TargetMethod")]   // or nameof(TargetClass.TargetMethod)
static class <Id>
{
    // Prefix returning false skips the original; set __result for non-void methods.
    static bool Prefix(/* original params, exact names */, ref <T> __result)
    {
        if (!Settings.On("<id>") || !<human team check>) return true; // run original
        __result = <cheated value>;
        return false;
    }
}
```

- Use a **Postfix** (`static void Postfix(ref T __result)`) when the original must still run for its side effects.
- For overloaded or private targets, use `static MethodBase TargetMethod() => AccessTools.Method(typeof(X), "Name", new[] { typeof(A) });`. `check-log.ps1` cannot see these targets, so confirm them in its `patched:` list.
- `ref` parameters and `__instance` follow Harmony's naming rules. A wrong parameter name makes the patch throw at startup, and the error shows in `gofootmod.log`.

## Runtime rules (learned the hard way)

- Godot loads the game into an `IsolatedComponentLoadContext`. 0Harmony is resolved by `Entry.HookHarmonyResolution` and must **not** be listed in `deps.json`: two copies break MonoMod.
- Never subclass `Node` or any Godot type in the mod: classes from the mod assembly get no Godot script binding. Build UI from stock nodes and connect signals with lambdas (`button.Pressed += ...`, `GetTree().ProcessFrame += ...`).
- `Entry.Init` must not reference Harmony types directly. Put Harmony code in methods it calls.
- Prefer **calculation** methods (a chance, cost, drain or multiplier) over methods that mutate save state. A mutation persists into the career save after the toggle is turned off.
- Online play: never patch `Online*` / `Net*` types, and make sure a patched shared method only changes the human team in an offline career.
