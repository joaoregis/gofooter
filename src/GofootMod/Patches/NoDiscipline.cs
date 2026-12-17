using System.Reflection.Emit;
using HarmonyLib;

namespace GofootMod.Patches;

// Junior indiscipline is an inline `rng.Randf() < 0.0025f` in ApplyHumanMatch (human team only).
// Swap the constant for a call that returns -1 (never) when the toggle is on.
[HarmonyPatch(typeof(JuniorProgressService), nameof(JuniorProgressService.ApplyHumanMatch))]
static class NoDiscipline
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
    {
        int hits = 0;
        foreach (var c in code)
        {
            if (c.opcode == OpCodes.Ldc_R4 && c.operand is float f && f == 0.0025f)
            {
                c.opcode = OpCodes.Call;
                c.operand = AccessTools.Method(typeof(NoDiscipline), nameof(Chance));
                hits++;
            }
            yield return c;
        }
        if (hits != 1) Log.Info($"ERROR nodiscipline: expected 1 indiscipline constant, found {hits}");
    }

    public static float Chance() => Settings.On("nodiscipline") && Human.Offline ? -1f : 0.0025f;
}
