---
name: add-feature
description: Add one cheat feature (Harmony patch + F1 menu toggle) to the Gofoot mod, from FEATURES.md target to verified in-game. Use for "add feature X", "implement <id>", or a row of FEATURES.md.
---

# Add a feature

Input: a feature id from `FEATURES.md` (or a new idea: add its row first).

1. **Locate.** Run `graphify query "<what the feature changes>"`, then read only the methods it points to in `decompiled/`. Pick the narrowest method that decides the value (a chance, cost, drain or multiplier). Work out how to tell the human team (usually `HumanCoachService.IsHumanTeam`). Note whether the method also runs for NPC teams or online play.
2. **Patch.** Create `src/GofootMod/Patches/<Id>.cs` from the template in `references/patch-template.md`, and follow its runtime rules.
3. **Register.** Add `new("<id>", "<rótulo em português>")` to `Menu.Features`.
4. **Review.** Before deploying, spawn a general-purpose sub-agent with the patch file and the target method's decompiled source. It must answer three questions. Does the patch affect only the human team? Can it run during online play? Does it mutate state that persists into the save, and is there a calculation method that would avoid that? Fix what it finds.
5. **Deploy.** Ask the user to close the game, then run `.\scripts\deploy.ps1`. It builds, snapshots the saves and installs.
6. **Verify.** If the patch changes state that persists (money, injuries, dismissals), first ask the user to test on a throwaway career, not their main save. The mod snapshots saves on every launch into `user://gofootmod_backups/`. Ask the user to launch through Steam, turn on the toggle (F1) and exercise the feature. Then run `.\scripts\check-log.ps1`, which must PASS. Also confirm the in-game effect with the user.
7. **Close.** In `FEATURES.md`, mark the row `done` with the confirmed target. Run `graphify update .`, then commit with no Claude co-author line.
