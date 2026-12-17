---
name: add-feature
description: Add one cheat feature (Harmony patch + F1 menu toggle) to the Gofoot mod, from FEATURES.md target to verified in-game. Use for "add feature X", "implement <id>", or a row of FEATURES.md.
---

# Add a feature

Input: a feature id from `FEATURES.md` (or a new idea: add its row first).

1. **Locate.** `graphify query "<what the feature changes>"`, then read only the methods it points to in `decompiled/`. Confirm the target: the narrowest method that decides the value (a chance, cost, or drain), and how to tell the human team (usually `HumanCoachService.IsHumanTeam(teamId)`). If the obvious target also runs for online play or NPC teams, filter for the human team inside the patch.
2. **Patch.** Create `src/GofootMod/Patches/<Id>.cs`:
   ```csharp
   [HarmonyPatch(typeof(TargetClass), "TargetMethod")]
   static class <Id>
   {
       static bool Prefix(/* params by exact name */, ref <T> __result)
       {
           if (!Settings.On("<id>") || !<human team check>) return true; // run original
           __result = <cheated value>;
           return false;
       }
   }
   ```
   Use a Postfix instead when the original must still run (side effects). Private/overloaded targets: `AccessTools.Method(typeof(X), "Name", new[] { typeof(A) })` in a `TargetMethod()`.
3. **Register.** Add `new("<id>", "<rótulo em português>")` to `Menu.Features`.
4. **Deploy.** Ask the user to close the game, then `.\scripts\deploy.ps1`.
5. **Verify.** Ask the user to open the game, enable the toggle (F1) and exercise the feature. Then read `gofootmod.log`: it must list `patched <TargetClass>.<TargetMethod>` and the toggle change, and no `ERROR`. A target that is not listed was not found: fix the name or signature.
6. **Close.** Mark the row `done` in `FEATURES.md` with the confirmed target, run `graphify update .`, commit (no Claude co-author line).
