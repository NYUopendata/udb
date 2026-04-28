# Accounting CLI Runtime Test Plan

Document metadata:
- Version: 1.5.8
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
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
- Given a related-ratio import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a related-ratio import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a related-ratio workbook is missing a required ratio header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a balance-of-payments import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a balance-of-payments import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a balance-of-payments workbook is missing a required balance header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a balance-sheet import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a balance-sheet import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a balance-sheet workbook is missing the required assets header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a tuition-fees-income import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a tuition-fees-income import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a tuition-fees-income workbook is missing the required total-income header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a cash-flow import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a cash-flow import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a cash-flow workbook is missing a required business header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-current-expenditure import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a private-current-expenditure import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-current-expenditure workbook is missing a required percent header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-capital-expenditure import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a private-capital-expenditure import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-capital-expenditure workbook is missing a required total header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given a private-all-incomes import is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a private-all-incomes import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a private-all-incomes workbook is missing a required percent header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given an importer is listed as migrated during adapter mode, when architecture tests run, then that importer must reference its Seed pipeline and must not reference the local legacy pipeline executor.
- Given all importers are migrated and no accounting importer still references the local legacy pipeline executor, when the transition architecture test still exists, then it must fail with a sunset message requiring legacy-removal cleanup and deletion of the test.
- Given shared accounting Seed support exists, when architecture tests run, then that support must not reference report-specific migrated types.
- Given a developer calls a legacy stage directly outside an executor/Seed adapter, when analyzer rules run, then `IPAC013` still reports the violation.

## AAA Test Cases

- Arrange runtime files with `EnvironmentName = Test`, alias `opendata -> HEIP_Conn_Test`, and a later local override for that named connection; Act load settings; Assert the resolved `Opendata` connection uses the later override and the test profile allows database write.
- Arrange runtime files with only a direct `ConnectionStrings:Opendata` value; Act load settings; Assert the direct connection remains usable and the debug profile still blocks database write.
- Arrange the default debug runtime profile; Act run `cash-flows import --target mssql`; Assert the request stops with the stable non-writing policy failure.
- Arrange the docker test database; Act execute readiness checks; Assert `SYS_SEQ`, `SYS_B_UNIVERSITY`, `ACCOUNTING_CASH_FLOWS_STATEMENT`, and `SEQ_RPT` are queryable and the legacy university lookup returns at least one match.
- Arrange the current production `opendata` route from ImportExcel settings; Act execute readiness check; Assert the result records either successful reachability facts or the exact transport failure preventing real import.
- Arrange a valid normalized financial-situation workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private CPA audit row whose detail counts conflict with the declared total; Act import with the Seed adapter; Assert the outcome fails with `PrivateCpaAuditCountMismatch` and public traces stop after `Validate`.
- Arrange a missing required financial-situation header; Act import with the Seed adapter; Assert the outcome fails before `PrepareWrite` and public traces stop after `ReadSource`.
- Arrange the related-ratio importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized related-ratio workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a related-ratio workbook missing the cash-flow ratio header; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the balance-of-payments importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized balance-of-payments workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a balance-of-payments workbook missing the accumulated profit and loss header; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the balance-sheet importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized balance-sheet workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a balance-sheet workbook missing `資產金額`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the tuition-fees-income importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized tuition-fees-income workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a tuition-fees-income workbook missing `總收入`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the cash-flow importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized cash-flow workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a cash-flow workbook missing a required business header; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the private-current-expenditure importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized private-current-expenditure workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-current-expenditure workbook missing `合計%`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the private-capital-expenditure importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized private-capital-expenditure workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-capital-expenditure workbook missing `合計`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the private-all-incomes importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized private-all-incomes workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private-all-incomes workbook missing `合計%`; Act import with the Seed adapter; Assert the outcome fails with `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange migrated importer inventory with `financial-situation`, `related-ratio`, `balance-of-payments`, `balance-sheet`, `tuitions-fees-income`, `cash-flows`, `private-current-expenditure`, `private-capital-expenditure`, and `private-all-incomes`; Act inspect importer references through architecture tests; Assert each importer references its Seed pipeline and does not reference `TrackedPipelineExecutor`.
- Arrange the future state where no accounting importer references the local `TrackedPipelineExecutor`; Act run the transition architecture test if it still exists; Assert the test fails with a sunset deletion instruction.
- Arrange shared accounting Seed support types; Act inspect direct type references; Assert the support layer does not reference `FinancialSituation`, `RelatedRatio`, `BalanceOfPayments`, `BalanceSheet`, `TuitionsFeesIncome`, `CashFlows`, `PrivateCurrentExpenditure`, `PrivateCapitalExpenditure`, or `PrivateAllIncomes` report-specific types.
- Arrange analyzer sample code with a Seed DataPipeline adapter wrapping a legacy stage; Act run analyzer tests; Assert `IPAC013` is not reported for the adapter and remains reported for ordinary direct calls.

## Technical Guards

- `CliSettings` owns environment resolution, file precedence, alias resolution, and direct fallback behavior.
- `PersistenceTargetPolicy` owns the shared target gating behavior for all accounting commands.
- `Infrastructure.Seed.DataPipeline` owns adapter-mode stage ordering and fail-stop execution.
- `IPAC013` adapter exception is limited to Seed DataPipeline stage adapters.
- `MigratedImporterBoundaryTests` is transition-only and must be removed when every accounting importer has left the local legacy executor boundary. The test intentionally fails if either the local executor is already removed or no accounting importer still references it.
- `AccountingSeedPipelineSupport` owns only shared context, trace recording, legacy-stage execution wrapping, and Seed error mapping. Report-specific Seed definitions, input wrappers, and outcome projection stay outside the helper.
- Tracked profile files must keep live connection-string values blank.
- Local override files for runtime secrets must remain gitignored.

## QA Review Gate Binding

Seed adapter test additions must satisfy `seed-adapter-qa-review-gate.md`:

- Existing reviewer: legacy public stage trace parity and failure halt projection.
- Exploratory reviewer: package restore through repo-local package source and missing-header halt behavior.
- QA reviewer: analyzer guard scope, deterministic issue codes, and rejection of weak implementation-only assertions.
