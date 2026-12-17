# Features

Every feature is a toggle in the F1 menu, applies only to the human team, and is a Harmony patch gated by `Settings.On("<id>")`.
"Target" methods come from the DLL's names and are **unconfirmed until read** in `decompiled/`. Several are state mutators (`Apply*`). Before using one, look for the calculation method that feeds it (a chance, cost or multiplier) and prefer that: a mutation persists in the save after the toggle is turned off.

| Status | Id | Feature | Target (to confirm) |
|---|---|---|---|
| done | — | Phase 0: loader, Harmony, F1 menu, `gofootmod.json` | `GameManager._Ready` |
| todo | `money` | Set team money | `FinanceService.GetBalance`, `ApplyTransferMoney` |
| todo | `salary1` | Salaries = 1 (contract untouched) | `CalculateMonthlyPayroll`, `TakePayablePayroll`, `ProcessWeeklySalaryFinances` |
| todo | `juniorsalary1` | Junior salaries = 1 | `CalculateMonthlyJuniorPayroll`, `CalculateJuniorSalary` |
| todo | `energy` | Energy always 100% | `ApplyEnergyDrain`, `ApplyLiveMinuteEnergy`, `ApplyMatchEnergyToTeam` |
| todo | `noinjury` | No injuries | `CalculateInjuryChance`, `CalculateSevereInjuryChance`, `ApplyInjury` |
| todo | `noyellow` | No yellow cards | `CalcYellowChance`, `RegisterYellowCard` |
| todo | `nored` | No red cards | `RegisterRedCard`, `GetAdditionalRedCardMultiplier` |
| todo | `nosuspension` | No suspensions | `IsPlayerSuspended`, `GetSuspensionGames` |
| todo | `tryoutmax` | Tryouts always max stars | `GetTryoutTalentChance`, `RollTryoutTalentRolls`, `GetTalentStarsForRoll` |
| todo | `tryoutfree` | Free tryouts | `CalculateTryoutBaseCost` |
| todo | `nodiscipline` | No indiscipline | `IndisciplineChance`, `ApplyDiscipline` |
| todo | `showtalent` | Reveal hidden talent | `IsTalentHidden` |
| todo | `training` | Training multiplier | `ApplyTraining` |
| todo | `sponsor2x` | Sponsors pay double | `GetSponsorMatchEarnings` |
| todo | `board` | Board always satisfied | `ApplyBoardDelta` |
| todo | `fans` | Fans always satisfied | `GetFanState`, `RegisterFanReaction` |
| todo | `nofire` | Never get fired (any prestige) | `IsDismissalDisabled`, `ProcessPendingDismissals`, `ApplyDismissal` |
