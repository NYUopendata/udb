# Accounting CLI Runtime Test Plan

Document metadata:
- Version: 1.6.3
- Status: implemented
- Last updated: 2026-04-29
- Changelog:
  - 1.6.3 / 2026-04-29: Added tuition-fees-income direct Seed-stage convergence guard for removing report adapter wrappers.
  - 1.6.2 / 2026-04-29: Added cash-flow direct Seed-stage convergence guard for removing report adapter wrappers.
  - 1.6.1 / 2026-04-29: Replaced transition-only legacy executor constructor tests with Seed pipeline boundary architecture coverage.
  - 1.6.0 / 2026-04-29: Added direct Seed-stage convergence analyzer scenarios for removing local `IStage`.
  - 1.5.9 / 2026-04-28: Added shared W2/W3 web-address Seed adapter scenarios and recorded transition boundary test sunset cleanup.
  - 1.5.8 / 2026-04-28: Added W3 `財2-6` private-all-incomes Seed adapter boundary and fail-stop scenarios.
  - 1.5.7 / 2026-04-28: Added W3 `財2-8` private-capital-expenditure Seed adapter boundary and fail-stop scenarios.
  - 1.5.6 / 2026-04-28: Added W3 `財2-7` private-current-expenditure Seed adapter boundary and fail-stop scenarios.
  - 1.5.5 / 2026-04-28: Added W1 `財2-1` cash-flow Seed adapter boundary and fail-stop scenarios.
  - 1.5.4 / 2026-04-28: Added W1 `財2-2` tuition-fees-income Seed adapter boundary and fail-stop scenarios.
  - 1.5.3 / 2026-04-28: Added W1 `財2-3` balance-sheet Seed adapter boundary and fail-stop scenarios.
  - 1.5.2 / 2026-04-28: Added architecture guard that shared accounting Seed support must stay report-neutral.
  - 1.5.1 / 2026-04-28: Tightened the transition test sunset trigger to fail when no accounting importer still references the local legacy executor.
  - 1.5.0 / 2026-04-28: Added transition architecture test for migrated importer boundaries with sunset deletion rule.
  - 1.4.0 / 2026-04-28: Added W3 `財2-10` balance-of-payments Seed adapter boundary and fail-stop scenarios.
  - 1.3.0 / 2026-04-28: Added W2 `財1-5` related-ratio Seed adapter boundary and fail-stop scenarios.
  - 1.2.0 / 2026-04-27: Bound Seed adapter tests to the three-round Existing/Exploratory/QA review gate.
  - 1.1.0 / 2026-04-27: Added Seed adapter-mode pipeline scenarios for stage order, fail-stop behavior, and analyzer guard scope.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for shared CLI runtime environment selection, connection resolution, and write gating.

## GWT Scenarios

- Given no explicit environment override is supplied, when the accounting CLI starts, then it uses the non-writing local runtime profile.
- Given the active runtime profile binds `opendata` to a named connection, when a later local override replaces that named connection value, then the CLI uses the latest active data source.
- Given an existing local setup only defines `ConnectionStrings:Opendata`, when the accounting CLI starts, then the same logical data source remains available.
- Given the local runtime profile is non-writing, when a user asks for database write, then the request is rejected before any database lookup or persistence side effects occur.
- Given the docker-backed test runtime profile is selected, when readiness is checked, then the required accounting import objects are queryable.
- Given the production runtime profile is selected, when no reachable production database is available, then readiness fails before real import is attempted.
- Given a financial-situation import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a validation failure occurs inside adapter mode, when Seed halts the pipeline, then later business/write stages are not projected in the public CLI stage trace.
- Given a related-ratio import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a related-ratio workbook is missing a required ratio header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a balance-of-payments import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a balance-of-payments workbook is missing a required balance header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a balance-sheet import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a balance-sheet workbook is missing the required assets header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a tuition-fees-income import is executed through direct Seed-stage mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a tuition-fees-income workbook is missing the required total-income header, when direct Seed-stage mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a cash-flow import is executed through direct Seed-stage mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a cash-flow workbook is missing a required business header, when direct Seed-stage mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-current-expenditure import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-current-expenditure workbook is missing a required percent header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-capital-expenditure import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-capital-expenditure workbook is missing a required total header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-all-incomes import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-all-incomes workbook is missing a required percent header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a web-address import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a web-address workbook is missing a required school-code header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given all importers are migrated and no accounting importer still references the local legacy pipeline executor, when sunset cleanup runs, then the local executor and transition architecture test are removed.
- Given all active accounting importers are in Seed adapter mode, when architecture tests inspect importer boundaries, then every public importer delegates to its report Seed pipeline.
- Given cash-flow has completed direct Seed-stage convergence, when architecture tests inspect accounting stage types, then no `CashFlowsSeed*Stage` adapter wrappers remain.
- Given tuition-fees-income has completed direct Seed-stage convergence, when architecture tests inspect accounting stage types, then no `TuitionsFeesIncomeSeed*Stage` adapter wrappers remain.
- Given shared accounting Seed support exists, when architecture tests run, then that support must not reference report-specific migrated types.
- Given direct Seed-stage convergence removes the local `IStage` contract, when analyzer rules run, then `[Stage]` classes remain valid without `IStage`.
- Given a developer calls a `[Stage]` behavior class directly outside a Seed adapter, when analyzer rules run, then `IPAC013` still reports the violation.

## AAA Test Cases

- Arrange runtime files with `EnvironmentName = Test`, alias `opendata -> HEIP_Conn_Test`, and a later local override for that named connection; Act load settings; Assert the resolved `Opendata` connection uses the later override and the test profile allows database write.
- Arrange runtime files with only a direct `ConnectionStrings:Opendata` value; Act load settings; Assert the direct connection remains usable and the debug profile still blocks database write.
- Arrange the default debug runtime profile; Act run `cash-flows import --target mssql`; Assert the request stops with the stable non-writing policy failure.
- Arrange the docker test database; Act execute readiness checks; Assert `SYS_SEQ`, `SYS_B_UNIVERSITY`, `ACCOUNTING_CASH_FLOWS_STATEMENT`, and `SEQ_RPT` are queryable and the legacy university lookup returns at least one match.
- Arrange the current production `opendata` route from ImportExcel settings; Act execute readiness check; Assert the result records either successful reachability facts or the exact transport failure preventing real import.
- Arrange a valid normalized financial-situation workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private CPA audit row whose detail counts conflict with the declared total; Act import with the Seed adapter; Assert the outcome fails with `PrivateCpaAuditCountMismatch` and public traces stop after `Validate`.
- Arrange a missing required financial-situation header; Act import with the Seed adapter; Assert the outcome fails before `PrepareWrite` and public traces stop after `ReadSource`.
- Arrange a valid normalized related-ratio workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a related-ratio workbook missing the cash-flow ratio header; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized balance-of-payments workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a balance-of-payments workbook missing the accumulated profit and loss header; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized balance-sheet workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a balance-sheet workbook missing `資產金額`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized tuition-fees-income workbook; Act import with direct Seed-stage execution; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a tuition-fees-income workbook missing `總收入`; Act import with direct Seed-stage execution; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized cash-flow workbook; Act import with direct Seed-stage execution; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a cash-flow workbook missing a required business header; Act import with direct Seed-stage execution; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized private-current-expenditure workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-current-expenditure workbook missing `合計%`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized private-capital-expenditure workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-capital-expenditure workbook missing `合計`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange a valid normalized private-all-incomes workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-all-incomes workbook missing `合計%`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange valid normalized W2 and W3 web-address workbooks; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a web-address workbook missing `學校代碼`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the post-sunset source tree; Act search runtime references; Assert the local `TrackedPipelineExecutor` class and `MigratedImporterBoundaryTests` no longer exist.
- Arrange all active public accounting importers; Act inspect their orchestration boundary; Assert each importer delegates to its report-specific Seed pipeline.
- Arrange cash-flow direct Seed-stage convergence; Act inspect accounting stage types; Assert `CashFlowsSeed*Stage` adapter wrappers are absent.
- Arrange tuition-fees-income direct Seed-stage convergence; Act inspect accounting stage types; Assert `TuitionsFeesIncomeSeed*Stage` adapter wrappers are absent.
- Arrange shared accounting Seed support types; Act inspect direct type references; Assert the support layer does not reference `FinancialSituation`, `RelatedRatio`, `BalanceOfPayments`, `BalanceSheet`, `TuitionsFeesIncome`, `CashFlows`, `PrivateCurrentExpenditure`, `PrivateCapitalExpenditure`, `PrivateAllIncomes`, or `WebAddress` report-specific types.
- Arrange analyzer sample code with a `[Stage]` sealed class that does not implement local `IStage`; Act run analyzer tests; Assert `IPAC010` is not reported.
- Arrange analyzer sample code with a Seed DataPipeline adapter wrapping a `[Stage]` behavior class; Act run analyzer tests; Assert `IPAC013` is not reported for the adapter and remains reported for ordinary direct calls.

## Technical Guards

- `CliSettings` owns environment resolution, file precedence, alias resolution, and direct fallback behavior.
- `PersistenceTargetPolicy` owns the shared target gating behavior for all accounting commands.
- `Infrastructure.Seed.DataPipeline` owns adapter-mode stage ordering and fail-stop execution.
- `IPAC013` adapter exception is limited to Seed DataPipeline stage adapters.
- Arbitrary executor type names do not bypass `IPAC013`; only Seed DataPipeline stage adapters may call stage behavior directly.
- Local `IStage` is removed; analyzer stage shape and direct-execution policy are bound to `[Stage]` classes.
- The local `TrackedPipelineExecutor` and `MigratedImporterBoundaryTests` have been removed after every accounting importer left the local legacy executor boundary.
- `AccountingSeedPipelineSupport` owns only shared context, trace recording, stage behavior execution wrapping, and Seed error mapping. Report-specific Seed definitions, input wrappers, and outcome projection stay outside the helper.
- Tracked profile files must keep live connection-string values blank.
- Local override files for runtime secrets must remain gitignored.

## QA Review Gate Binding

Seed adapter test additions must satisfy `seed-adapter-qa-review-gate.md`:

- Existing reviewer: legacy public stage trace parity and failure halt projection.
- Exploratory reviewer: package restore through repo-local package source and missing-header halt behavior.
- QA reviewer: analyzer guard scope, deterministic issue codes, and rejection of weak implementation-only assertions.
