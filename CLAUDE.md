# CLAUDE.md

## Project
Personal, offline-only mod for Gofoot (Steam; Godot 4.7 + C# .NET 8). An F1 in-game menu toggles cheats (money, salaries, energy, injuries, cards, tryouts, ...) for the human team. Plan and status: `FEATURES.md`.

## How it works
- Game logic lives in `<game>\data_BrasfootRevival_windows_x86_64\BrasfootRevival.dll` (not obfuscated).
- `tools/Patcher` (Mono.Cecil) prepends `GofootMod.Entry.Init(this)` to `GameManager._Ready` and adds `GofootMod.dll` + `0Harmony.dll` to the game's `deps.json`. It always patches from `backup/pristine/` and refreshes that copy when it finds an unpatched (e.g. Steam-updated) game DLL.
- `src/GofootMod` (net8.0): `Entry` (Harmony.PatchAll), `Menu` (F1 panel; plain Godot nodes + signal lambdas, never subclass Node), `Settings` (`gofootmod.json`), `Log` (`gofootmod.log`, both in the game data folder).

## Key paths
- `decompiled/`: ILSpy output of the game DLL (read-only reference, gitignored). Regenerate: `ilspycmd -p -o decompiled -r <gameData> backup/pristine/BrasfootRevival.dll`
- `graphify-out/`: graph of `decompiled/` + `src/` (gitignored)
- `backup/pristine/`: original game DLL + deps.json; `backup/saves/`: save copy

## Commands
- Deploy (game closed): `.\scripts\deploy.ps1`. The mod snapshots the saves on every launch into `%APPDATA%\Godot\app_userdata\BrasfootRevival\gofootmod_backups\` and keeps 5. · restore original: `.\scripts\deploy.ps1 uninstall`
- Check the latest run (after launching through Steam): `.\scripts\check-log.ps1` (PASS/FAIL; details in `<gameData>\gofootmod.log` and `%APPDATA%\Godot\app_userdata\BrasfootRevival\logs\godot.log`)

## Conventions
- One feature = one file `src/GofootMod/Patches/<Id>.cs` + one `Menu.Features` entry + one `FEATURES.md` row.
- Every patch returns early unless `Settings.On(id)` and the object belongs to the human team (`HumanCoachService.IsHumanTeam`).
- Prefer patching the narrowest calculation (a chance/cost function) over state-mutating methods; never write to the save directly.
- Add a feature with `/add-feature`; after a Steam update use `/game-update`.

## Constraints
- Offline career only: never patch anything under `Online*`/`Net*`.
- Never commit `decompiled/`, `backup/`, or game files.
- Commits carry only the user's name: no Claude co-author lines.
