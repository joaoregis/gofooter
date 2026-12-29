---
name: game-update
description: Bring the mod back after Steam updates Gofoot (mod stops loading, F1 menu gone, or the Mods tab missing from the options). Reinstalls the loader, refreshes the decompiled source and graph, then re-validates every patch target.
---

# After a game update

A Steam update overwrites `BrasfootRevival.dll` and `deps.json`. The game keeps working, but without the mod.

1. **Confirm.** Ask the user to close the game. Note the game version printed at the top of `%APPDATA%\Godot\app_userdata\BrasfootRevival\logs\godot.log` (`Gofoot x.y.z`).
2. **Reinstall.** Run `..\gofoot-mod-loader\scripts\deploy.ps1`: it sees an unpatched DLL, keeps it in `<gameData>\original\` and patches the game. Then run `.\scripts\deploy.ps1` here. If a build fails, something it uses changed: fix the compile errors, in the loader first (its `CLAUDE.md` says how).
3. **Re-decompile.** Run `Remove-Item -Recurse decompiled`, then `ilspycmd -p -o decompiled -r <gameData> <gameData>/original/BrasfootRevival.dll`.
4. **Re-graph.** Run `graphify extract . --code-only --no-gitignore --force --exclude backup --exclude bin --exclude obj` (about 35 s, no API cost). Don't use `graphify update .` here: `decompiled/` is gitignored, so it skips the new game code, and with `--force` it drops the game from the graph. Check that a class new in this version is in `graphify-out/graph.json`.
5. **Verify.** Ask the user to launch through Steam and open a career. Then run `.\scripts\check-log.ps1`.
6. **Fix broken targets.** For each `not patched` or `ERROR` line, find the method's new name or signature with `graphify query`. Fix the patch the same way as in `/add-feature`, from step 2 on. Record the change in the `FEATURES.md` target column.
7. **Close.** Commit with the game version in the message (for example `Update patches for Gofoot 0.6.6`), with no Claude co-author line.
