# Features

Every feature is a toggle in the F1 menu, applies only to the human team, and is a Harmony patch gated by `Settings.On("<id>")`.
Targets below are confirmed in `decompiled/` (game 0.6.5, re-checked on 0.7.6). Shared human/offline checks live in `src/GofootMod/Human.cs`. Several are state mutators (`Apply*`). Before using one, look for the calculation method that feeds it (a chance, cost or multiplier) and prefer that: a mutation persists in the save after the toggle is turned off.

| Status | Id | Feature | Target |
|---|---|---|---|
| done | — | Phase 0: loader, Harmony, F1 menu, `gofootmod.json` | `GameManager._Ready` |
| done | `money` | Inject money (amount + income category) | Menu button → `FinanceService.Credit` (`Money.cs`) |
| done | `salary1` | Salaries = 1 (contract untouched) | `PayrollService.SumSalaryArray` (GDict), `RecordSalaryChange` |
| done | `juniorsalary1` | Junior salaries = 1 | `JuniorService.CalculateMonthlyJuniorPayroll` |
| done | `energy` | Energy always 100% | `MatchEngine.ApplyLiveMinuteEnergy(LiveMatch, float)` |
| done | `noinjury` | No injuries | `PlayerInjuryService.TryCreateMatchInjury` (random events not covered) |
| done | `noyellow` | No yellow cards | `MatchEngine.CalcYellowChance` |
| done | `nored` | No red cards | `MatchEngine.CalcDirectRedChance`, `CalcYellowChance` (2nd yellow) |
| done | `nosuspension` | No suspensions | `PlayerDisciplineService.ApplyTeamMatch` (betting bans not covered) |
| done | `tryoutmax` | Tryouts always max stars | `AcademyService.RollTryoutTalentRolls` |
| done | `tryoutfree` | Free tryouts | `JuniorService.CalculateTryoutBaseCost` |
| done | `nodiscipline` | No indiscipline | Transpiler on `JuniorProgressService.ApplyHumanMatch` (0.0025f) |
| done | `showtalent` | Reveal hidden talent | `CareerDifficulty.IsTalentHidden` |
| done | `training` | Training multiplier | `PlayerDevelopmentService.WriteAttributes` (gains x2) |
| done | `sponsor2x` | Sponsors pay double | `FinanceService.ApplyCredit` (Sponsorship) |
| done | `board` | Board always satisfied | `CoachConfidenceService.ApplyDifficulty`, `CoachSupportService.GetBoardState` |
| done | `fans` | Fans always satisfied | `CoachSupportService.GetFanState` |
| done | `nofire` | Never get fired (any prestige) | `CoachConfidenceService.IsDismissalDisabled` |
| done | `result_win` / `result_draw` / `result_lose` / `result_fixed` | Force match result (menu selector); `result_fixed` ends normal time at an exact score (`result_for` x `result_against`, goals spread so all are due by 80', never past the target, shootout left to chance) | `MatchEngine.ProcessShotOutcome` + `BuildShotNarrationSnapshot`, `PenaltyAttemptService.Resolve` (ctx: `ResolvePenalty`, `PenaltyShootout.TakeKick`). From minute 85 forces a shot for the side that must score (`ResolveAction` prefix + transpiler on `ChooseAction`). Single match only, ignores two-leg aggregate |
| done | `transferwindow` | Transfer window always open for human deals | `TransferWindowService.IsOpenFor`, `IsOpenForHuman` (off inside `NpcTransferAIService.RunMonthly` and `WorkAhead`). Calendar untouched; dashboard icon still shows real window |
| done | `phase_1..5` | Pin squad form (fase) to a chosen bucket (menu selector) | Writes `fase` after `PlayerDailyTickService.Apply` and `PlayerPhaseValueService.Apply`, and on selection |
| done | `juniorfire` | Juniors at max fire (momento +3, 1.9x growth) | `JuniorProgressService.ApplyHumanMatch` (prefix/postfix + transpiler on `GetMultiplier` call) |
| done | `release` (action) | Release a senior player for free from the F1 list | `TransferService.TryFindFreeTransferDestination` + `ReleasePlayerFreeIntent` via `GameIntents`; expired contract: `ResolveContractsIntent` (the game's own "Dispensar") |
| done | `juniordev` (action) | Set a junior's development % (0-100) from the F1 list | writes `desenvolvimento`, then `JuniorService.EnsureJuniorDefaults` |
| done | `leagues` (action) | Enrol the human team in a competition of its country from next season (F1 "Competições" button, no toggle) | pending list in save key `gofootmod_league_add`; postfix `NationalCompetitionService.RefreshCupEntries` (season change) adds the team, weakest club leaves or swaps into the team's old spot |
| done | `joboffer` (action) | Any club offers the human coach its job (F1 "Proposta de clube" button: search + country/competition/vacant filters, no toggle) | game's private `CoachJobMarketService.CreatePlayerOffer` (reflection, reason "interest"); accepted by the game's own `AcceptStandingOffer` |
