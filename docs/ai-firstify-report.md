# AI-Firstify Assessment Report

**Project:** gofooter (personal offline mod for Gofoot)
**Date:** 2026-12-17
**Mode:** Re-engineer

## Overall Score

| Dimension | Score | Summary |
|-----------|-------|---------|
| 1. Project Structure | GREEN | CLAUDE.md is 29 lines, a .gitignore keeps game code out, git is initialized, and the 12 tracked files are organized. |
| 2. Agent Architecture | GREEN | No LLM calls or agent frameworks; Claude Code is the only AI layer. |
| 3. Skill Usage | YELLOW | There is one prescriptive skill (`add-feature`). The other repeated workflow, recovering after a Steam update, is not captured, and the skill has no references/ or scripts/. |
| 4. Scope & Complexity | GREEN | The only UI is the in-game menu, which is the product. Two small projects and one script, no extra infrastructure. |
| 5. Context Hygiene | GREEN | CLAUDE.md is short and points to FEATURES.md. decompiled/ (877 files) is gitignored and reached through graphify. |
| 6. Safety | YELLOW | No credentials, and the game files are restorable (`backup/pristine`, `deploy.ps1 uninstall`). But no save backup is taken before deploys that change persisted state. |
| 7. Workflow Design | YELLOW | The skill is step-by-step, but verifying a run means reading the log by hand, and there is no independent review of patches. |

## Priority Recommendations

1. **[HIGH]** Back up the save folder automatically before each install, because cheat patches (money, salaries) write into the career save: ~10 lines in `deploy.ps1`.
2. **[HIGH]** Add `scripts/check-log.ps1`. It should read the latest run in `gofootmod.log`, fail on `ERROR`, and fail on any `[HarmonyPatch]` target in `src/` that was not reported as patched. This turns the verify step into a deterministic check: ~30 lines.
3. **[MEDIUM]** Capture the post-Steam-update workflow as a `game-update` skill. Steps: redeploy (which refreshes the pristine copy), re-decompile, `graphify update`, check the log, and fix broken targets. ~30 lines.
4. **[MEDIUM]** Add a review step with a sub-agent to `add-feature`. The reviewer checks the human-team filter, whether the patch touches the online code paths, and whether a mutating patch could corrupt the save. ~5 lines.
5. **[MEDIUM]** Move the patch template and the runtime quirks into `add-feature/references/patch-template.md` (progressive disclosure). The quirks are: the isolated ALC, never subclassing Node, and Harmony resolution. ~20 lines.
6. **[LOW]** Add the generic secret patterns (`.env`, `*.pem`, `credentials.json`) to `.gitignore` as a guard. No secrets exist today: 1 minute.

## Detailed Findings

### Dimension 1: Project Structure
- Good: `CLAUDE.md` (29 lines) covers how it works, key paths, commands, conventions and constraints.
- Good: `.gitignore` excludes the build output, `decompiled/`, `backup/` and `graphify-out/`, so no game code is tracked.
- Good: git is initialized and the commit carries only the user's name.
- Minor: there is a single commit (new project); expected.

### Dimension 2: Agent Architecture
- `grep` for openai/anthropic/langchain/messages.create in src/, tools/ and scripts/ found nothing.
- The mod is deterministic code (Harmony patches). AI is used only at development time, through Claude Code.

### Dimension 3: Skill Usage
- `.claude/skills/add-feature/SKILL.md`: 28 lines, 6 numbered steps, with frontmatter. It is prescriptive.
- Missing: there is no references/ or scripts/, and the code template is inline.
- Missing: the "Steam updated the game" workflow will repeat on every update. It needs the pristine copy refreshed, a fresh decompile, a graph update and target re-validation, and none of that is written down.

### Dimension 4: Scope & Complexity
- 12 tracked files. The F1 menu is the requested product, not an unnecessary frontend.
- The loader is minimal: 2 IL instructions plus one deps.json entry. No database, auth or deployment pipeline.
- Phase 0 has no speculative feature code. Features are planned in FEATURES.md, not stubbed.

### Dimension 5: Context Hygiene
- CLAUDE.md is far under 200 lines. The feature plan lives in FEATURES.md.
- The large reference material (decompiled game code) is not in the context. The CLAUDE.md rule routes it through `graphify query`.
- `.repowise/` sits in the root (gitignored), from a tool the user has installed. It does no harm.

### Dimension 6: Safety
- Credential grep: only binary hits in bin/obj (the word "token" inside DLLs). No `.env` files are tracked.
- Game files: the Patcher always patches from `backup/pristine`, verifies its own output, and `uninstall` restores the originals. `deploy.ps1` refuses to run while the game is open.
- Gap: the save is backed up once, by hand (`backup/saves/`). Patches that change money or salaries persist into the save, and nothing snapshots it before a new mod version runs.
- Constraint documented: "never patch Online*/Net*". The game has online multiplayer code (`OnlineService`, `NetSession`).

### Dimension 7: Workflow Design
- Prescriptive: `add-feature` goes from locate to patch, register, deploy, verify and close.
- Validation: the Patcher self-checks the install. Runtime verification (did every patch apply?) means reading the log by eye.
- There is no creation/review split for patches.

## Reviewer Adjustments (sub-agent review)

- Accepted:
  - Save backup moved from deploy time to every game launch (`Entry.BackupSaves`), because toggles persist between sessions.
  - The Patcher now writes the DLL to a temp file and then moves it into place.
  - The Patcher now warns loudly when the game was updated.
  - `check-log.ps1` gained static checks (`Settings.On` gate, no `Online*`/`Net*`, `IsHumanTeam` warning).
  - The review step is now treated as HIGH.
  - A throwaway-save rule was added for mutating patches.
  - FEATURES.md now warns that several targets are mutators.
- Rejected:
  - "The `Gofoot` process name is unverified": `Get-Process` showed `Gofoot` running.
  - "check-log must fail without init/menu ready": it already did. The reviewer read the report text written before the script.

## Changes Made

| Action | File | Description |
|--------|------|-------------|
| Modified | src/GofootMod/Entry.cs | `BackupSaves()`: snapshots `user://saves` into `user://gofootmod_backups/<timestamp>` on every launch, keeps 5 |
| Created | scripts/check-log.ps1 | Deterministic PASS/FAIL: static patch rules plus the latest run (init, menu, no ERROR, every declared target patched). Tested both PASS and FAIL. |
| Modified | tools/Patcher/Program.cs | Atomic DLL write (temp then move); "game was updated, run /game-update" warning |
| Modified | scripts/deploy.ps1 | Points to the in-mod save backup |
| Created | .claude/skills/game-update/SKILL.md | Post-Steam-update workflow (reinstall, re-decompile, re-graph, verify, fix targets) |
| Created | .claude/skills/add-feature/references/patch-template.md | Patch template and runtime rules (progressive disclosure) |
| Modified | .claude/skills/add-feature/SKILL.md | Sub-agent review step, throwaway-save rule, check-log gate, template moved out |
| Modified | CLAUDE.md, FEATURES.md | Commands updated; mutator warning |
| Modified | .gitignore | Secret patterns as a guard |

## Still Needs Human Decision

- [ ] How many save backups to keep (default chosen: the last 5, about 90 MB each).
- [ ] Whether `deploy.ps1` should launch the game through Steam after installing. It is left manual, because launching outside Steam disables Steam features.

## Recommended Next Steps

1. Confirm that the F1 menu shows in game.
2. Implement phase 1 features with `/add-feature` (start with `nofire`: the game already has an `IsDismissalDisabled` switch).
3. After the next Steam patch, run `/game-update`.
