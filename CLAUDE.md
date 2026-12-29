# CLAUDE.md

## Project
Mod for Gofoot (Steam; Godot 4.7 + C# .NET 8). An F1 in-game menu toggles cheats (money, salaries, energy, injuries, cards, tryouts, ...) for the human team. Plan and status: `FEATURES.md`.

## How it works
- Game logic lives in `<game>\data_BrasfootRevival_windows_x86_64\BrasfootRevival.dll` (not obfuscated).
- The game is patched by [Gofoot Mod Loader](https://github.com/joaoregis/gofoot-mod-loader), cloned at `..\gofoot-mod-loader`. This repository is one of its mods: `<game>\mods\gofooter\` (`GofootMod.dll` + `mod.json`).
- `src/GofootMod` (net8.0): `Entry` (`IMod.Load`: patches + menu), `Menu` (F1 panel; plain Godot nodes + signal lambdas, never subclass Node), `Settings` and `Log` (thin wrappers over the loader's: `<game>\mods\config\gofooter.json`, `<game>\mods\loader.log`).

## Key paths
- `decompiled/`: ILSpy output of the game DLL (read-only reference, gitignored). Regenerate: `ilspycmd -p -o decompiled -r <gameData> <gameData>/original/BrasfootRevival.dll`
- `graphify-out/`: graph of `decompiled/` + `src/` (gitignored)
- `<gameData>\original\`: untouched game DLL + deps.json, kept by the loader. `backup/` (gitignored) holds older local copies; the gofoot-db project reads `backup/pristine/`

## Commands
- Deploy (game closed; the loader must be installed): `.\scripts\deploy.ps1` · remove: `.\scripts\deploy.ps1 uninstall`. The loader copies the saves on every launch into `%APPDATA%\Godot\app_userdata\BrasfootRevival\mod_backups\` and keeps 5.
- Check the latest run (after launching through Steam): `.\scripts\check-log.ps1` (PASS/FAIL; details in `<game>\mods\loader.log` and `%APPDATA%\Godot\app_userdata\BrasfootRevival\logs\godot.log`)

## Conventions
- Use the loader's API (`Career`, `Club`, `Player`) where it covers the need; patch the game directly for the rest.
- One feature = one file `src/GofootMod/Patches/<Id>.cs` + one `Menu.Features` entry + one `FEATURES.md` row.
- Every patch returns early unless `Settings.On(id)` and the object belongs to the human team (`HumanCoachService.IsHumanTeam`).
- Prefer patching the narrowest calculation (a chance/cost function) over state-mutating methods; never write to the save directly.
- Add a feature with `/add-feature`; after a Steam update use `/game-update`.

## Constraints
- Never commit `decompiled/`, `backup/`, or game files.
- Commits carry only the user's name: no Claude co-author lines.
