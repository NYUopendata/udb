# Accounting CLI Runtime Worklog

Document metadata:
- Version: 1.8.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.8.0 / 2026-04-28: Added W1 `財2-1` cash-flow Seed adapter migration and acceptance evidence.
  - 1.7.0 / 2026-04-28: Added W1 `財2-2` tuition-fees-income Seed adapter migration and acceptance evidence.
  - 1.6.0 / 2026-04-28: Added W1 `財2-3` balance-sheet Seed adapter migration and acceptance evidence.
  - 1.5.0 / 2026-04-28: Added shared accounting Seed support helper for migrated adapter-mode importers.
  - 1.4.0 / 2026-04-28: Added transition architecture guard for migrated importer boundaries and sunset deletion rule.
  - 1.3.0 / 2026-04-28: Added W3 `財2-10` balance-of-payments Seed adapter migration and acceptance evidence.
  - 1.2.0 / 2026-04-28: Added W2 `財1-5` related-ratio Seed adapter migration and acceptance evidence.
  - 1.1.0 / 2026-04-27: Added real W4 `財2-9/114年全部畫面` JSON, MSSQL insert, and verifier acceptance evidence.
  - 1.0.0 / 2026-04-27: Recorded `Infrastructure.Seed.DataPipeline` adapter-mode pilot for financial-situation import.

## Session

- Date: 2026-04-27
- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Use `Infrastructure.Seed` 3.2.0 as the bottom-layer pipeline executor for the first accounting importer through adapter mode.

## Work Completed

- Added a Seed DataPipeline adapter runner for `financial-situation import`.
- Kept existing financial-situation report stages as the behavior source during the pilot.
- Preserved the public CLI `FinancialSituationImportOutcome` and `StageTrace` shape.
- Mapped legacy `ValidationIssue` failures through Seed error results and back to CLI outcome issues.
- Narrowed analyzer rule `IPAC013` so direct legacy stage execution remains blocked except inside Seed DataPipeline stage adapters.
- Added adapter-mode contract amendments and the legacy removal gate plan.
- Added three-round PO/System Architecture/QA contract review artifact.
- Added three-round Existing/Exploratory/QA review gate artifact.
- Ran the current W4 `財2-9/114年全部畫面` normalized workbook through JSON and MSSQL targets after Seed adapter wiring.
- Verified MSSQL rows back against the normalized workbook with the financial-situation acceptance verifier.

## Verification

- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter FinancialSituationImporterFunctionalTests`: 6 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx`: 167 passed, 0 failed; restore resolved `Infrastructure.Seed` 3.2.0 from `src/cli/packages`.
- After adding the three-round review artifacts, `dotnet test src/cli/IPWeb.AccountingImport.slnx` passed again: 167 passed, 0 failed.
- Real W4 `財2-9/114年全部畫面` JSON import: `success = true`, `sourceRowCount = 36`, `preparedRowCount = 100`, stage trace completed all seven public stages.
- Real W4 `財2-9/114年全部畫面` MSSQL insert: `success = true`, `committedRowCount = 100`, `insertedRowCount = 100`, `updatedRowCount = 0`.
- `verify_financial_situation_mssql_acceptance.py`: `success = true`, `databaseRowCount = 100`, `expandedRowCount = 100`, `actualSeqRptNowValue = 100`, numeric sums matched for `COUNT`, `RPT_SEQ`, and `YEAR`.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter Debug_environment_rejects_mssql_target_before_database_lookup`: 1 passed after pinning the Debug environment inside the test to avoid ignored local acceptance settings.
- Final `dotnet test src/cli/IPWeb.AccountingImport.slnx`: 167 passed, 0 failed.

## Dependency Note

The CLI resolves `Infrastructure.Seed` by `PackageReference` from `src/cli/packages`. The repository-local packages were produced from local `kernal` commit `f8b02d92e16bd2146acb11b434da706c13527ed7`, tag `v3.2.0`.

## Session - 2026-04-28

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Migrate W2 `財1-5` `related-ratio import` as the second Seed adapter-mode importer.

## Work Completed - 2026-04-28

- Added `RelatedRatioSeedPipeline` using `Infrastructure.Seed.DataPipeline`.
- Updated `RelatedRatioImporter` so it no longer accepts the local `TrackedPipelineExecutor`.
- Preserved existing related-ratio stages as the behavior source for header validation, four-row expansion, percent parsing, write-plan shaping, persistence, and public CLI outcome projection.
- Added red-first boundary coverage plus success/failure public stage trace assertions.
- Added `accounting.related_ratio.import` 1.1.0 contract/narrative/changelog amendments.
- Added three-round PO/System Architecture/QA contract review and three-round Existing/Exploratory/QA gate artifacts for related-ratio.
- Updated the Seed adoption plan and agent-effectiveness evaluation.

## Verification - 2026-04-28

- Red-first: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter RelatedRatioImporterFunctionalTests` failed before implementation because `RelatedRatioImporter` still accepted `TrackedPipelineExecutor`.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter RelatedRatioImporterFunctionalTests`: 4 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- Green: `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 46 passed, integration 4 passed, architecture 4 passed, unit 107 passed.
- Real W2 `財1-5` JSON import: `success = true`, `sourceRowCount = 46`, `preparedRowCount = 184`, stage trace completed all seven public stages, database side effects false.
- Real W2 `財1-5` MSSQL insert: `success = true`, `committedRowCount = 184`, database side effects true.
- `verify_related_ratio_mssql_acceptance.py`: `success = true`, `databaseRowCount = 184`, `expandedRowCount = 184`, `actualSeqRptNowValue = 184`, numeric sums matched for `RPT_SEQ = 16836` and `ACCOUNTING_PERCENT = 22844.56`.
- Cleanup: re-ran `docker/accounting-import-mssql/run.sh`; report tables and `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to clean test baseline.

## Session - 2026-04-28 Migrated Importer Boundary Guard

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Add the transition architecture test that replaces per-importer constructor-boundary checks as the reusable guard during adapter mode.

## Work Completed - 2026-04-28 Migrated Importer Boundary Guard

- Added `MigratedImporterBoundaryTests`.
- The test checks the migrated importer inventory:
  - `FinancialSituationImporter` -> `FinancialSituationSeedPipeline`
  - `RelatedRatioImporter` -> `RelatedRatioSeedPipeline`
  - `BalanceOfPaymentsImporter` -> `BalanceOfPaymentsSeedPipeline`
- The test asserts migrated importers reference their Seed pipeline and do not reference the local `TrackedPipelineExecutor`.
- Added sunset behavior: if local `TrackedPipelineExecutor` no longer exists, or if no accounting importer still references it, the test fails with an instruction to run the legacy-removal cleanup and delete this transition test.
- Updated test plan, adoption plan, handoff, and evaluation notes with the sunset deletion rule.

## Verification - 2026-04-28 Migrated Importer Boundary Guard

- First run exposed a test-authoring gap: reflection only inspected public members and missed private Seed pipeline fields.
- Fixed reflection scope to include public/non-public instance/static members.
- Sunset refinement run exposed that this xUnit version has no `Assert.NotEmpty(collection, message)` overload; kept the explicit sunset message by using `Assert.True(legacyBoundImporters.Length > 0, message)`.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 5 passed.

## Session - 2026-04-28 Balance Of Payments

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Migrate W3 `財2-10` `balance-of-payments import` as the third Seed adapter-mode importer.

## Work Completed - 2026-04-28 Balance Of Payments

- Added `BalanceOfPaymentsSeedPipeline` using `Infrastructure.Seed.DataPipeline`.
- Updated `BalanceOfPaymentsImporter` so it no longer accepts the local `TrackedPipelineExecutor`.
- Preserved existing balance-of-payments stages as the behavior source for header validation, one-row mapping, amount parsing, write-plan shaping, persistence, and public CLI outcome projection.
- Added red-first boundary coverage plus success/failure public stage trace assertions.
- Added `accounting.balance_of_payments.import` 1.1.0 contract/narrative/changelog amendments.
- Added three-round PO/System Architecture/QA contract review and three-round Existing/Exploratory/QA gate artifacts for balance-of-payments.
- Updated the Seed adoption plan and agent-effectiveness evaluation.

## Verification - 2026-04-28 Balance Of Payments

- Red-first: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceOfPaymentsImporterFunctionalTests` failed before implementation because `BalanceOfPaymentsImporter` still accepted `TrackedPipelineExecutor`.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceOfPaymentsImporterFunctionalTests`: 3 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- Green: `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 47 passed, integration 4 passed, architecture 4 passed, unit 107 passed.
- Real W3 `財2-10` JSON import: `success = true`, `sourceRowCount = 102`, `preparedRowCount = 102`, stage trace completed all seven public stages, database side effects false.
- Real W3 `財2-10` MSSQL insert: `success = true`, `committedRowCount = 102`, database side effects true.
- `verify_balance_of_payments_mssql_acceptance.py`: `success = true`, `databaseRowCount = 102`, `expandedRowCount = 102`, `actualSeqRptNowValue = 102`, numeric sums matched for `RPT_SEQ`, `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS`.
- Cleanup: re-ran `docker/accounting-import-mssql/run.sh`; report tables and `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to clean test baseline.

## Session - 2026-04-28 Shared Accounting Seed Support

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Extract the repeated Seed adapter support shared by the three migrated importers before starting the fourth importer.

## Work Completed - 2026-04-28 Shared Accounting Seed Support

- Added `AccountingSeedPipelineSupport`.
- Moved shared Seed pipeline context, source-row count, public stage trace recording, legacy exception mapping, and Seed error-to-validation issue mapping into the helper.
- Updated `FinancialSituationSeedPipeline`, `RelatedRatioSeedPipeline`, and `BalanceOfPaymentsSeedPipeline` to use the shared helper.
- Kept report-specific Seed definitions, prepare/commit/project input wrappers, and outcome projection inside each report pipeline.
- Added `AccountingSeedSupportBoundaryTests` to keep the helper report-neutral.
- Updated test plan, adoption plan, handoff, and agent-effectiveness evaluation.

## Verification - 2026-04-28 Shared Accounting Seed Support

- First functional test run exposed that `ErrorCollection<T>` still requires `Infrastructure.Seed.Errors.ServiceErrors` in the report-specific Seed pipeline files; restored that using in the three files.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter "FinancialSituationImporterFunctionalTests|RelatedRatioImporterFunctionalTests|BalanceOfPaymentsImporterFunctionalTests"`: 13 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 6 passed.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 47 passed, architecture 6 passed, integration 4 passed, unit 107 passed.

## Session - 2026-04-28 Balance Sheet

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Migrate W1 `財2-3` `balance-sheet import` as the fourth Seed adapter-mode importer and the first importer using `AccountingSeedPipelineSupport` from the start.

## Work Completed - 2026-04-28 Balance Sheet

- Added `BalanceSheetSeedPipeline` using `Infrastructure.Seed.DataPipeline`.
- Updated `BalanceSheetImporter` so it no longer accepts the local `TrackedPipelineExecutor`.
- Reused `AccountingSeedPipelineSupport` for context, stage trace recording, legacy exception mapping, and Seed error mapping.
- Preserved existing balance-sheet stages as the behavior source for header validation, one-row mapping, amount and percent parsing, write-plan shaping, persistence, and public CLI outcome projection.
- Added red-first constructor boundary coverage plus success/failure public stage trace assertions.
- Updated `MigratedImporterBoundaryTests` with `BalanceSheetImporter -> BalanceSheetSeedPipeline`.
- Updated `AccountingSeedSupportBoundaryTests` so the shared helper remains report-neutral after adding balance sheet.
- Added `accounting.balance_sheet.import` 1.2.0 contract/narrative/changelog amendments.
- Added three-round PO/System Architecture/QA contract review and three-round Existing/Exploratory/QA gate artifacts for balance-sheet.
- Updated the Seed adoption plan, runtime test plan, handoff, and agent-effectiveness evaluation.

## Verification - 2026-04-28 Balance Sheet

- Red-first: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceSheetImporterFunctionalTests` failed before implementation because `BalanceSheetImporter` still accepted `TrackedPipelineExecutor`.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceSheetImporterFunctionalTests`: 4 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 6 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- Green: `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 48 passed, architecture 6 passed, integration 4 passed, unit 107 passed.
- Real W1 `財2-3` normalization: success true, 102 source rows, checksum `ddd10a21d62e85db5eb47b7fae4170a1acdb63d54859e0d016d7b17fad08a149`.
- Real W1 `財2-3` JSON import: `success = true`, `sourceRowCount = 102`, `preparedRowCount = 102`, stage trace completed all seven public stages, database side effects false.
- Real W1 `財2-3` MSSQL insert: `success = true`, `committedRowCount = 102`, database side effects true.
- First verifier run against the original workbook path failed only on file-name-inferred `YEAR_TYPE` and `DATA_SOURCE`; reran against the actual imported normalized workbook path.
- `verify_balance_sheet_mssql_acceptance.py`: `success = true`, `databaseRowCount = 102`, `actualSeqRptNowValue = 102`, numeric sums matched for `LIABILITIES = 48226906`, `ASSETS = 642967491`, and `BALANCE_PERCENT = 662.75`.
- Cleanup: re-ran `docker/accounting-import-mssql/run.sh`; report tables and `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to clean test baseline.

## Session - 2026-04-28 Tuitions Fees Income

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Migrate W1 `財2-2` `tuitions-fees-income import` as the fifth Seed adapter-mode importer and the second importer using `AccountingSeedPipelineSupport` from the start.

## Work Completed - 2026-04-28 Tuitions Fees Income

- Added `TuitionsFeesIncomeSeedPipeline` using `Infrastructure.Seed.DataPipeline`.
- Updated `TuitionsFeesIncomeImporter` so it no longer accepts the local `TrackedPipelineExecutor`.
- Reused `AccountingSeedPipelineSupport` for context, stage trace recording, legacy exception mapping, and Seed error mapping.
- Preserved existing tuition-fees-income stages as the behavior source for header validation, one-row mapping, amount and percent parsing, write-plan shaping, persistence, and public CLI outcome projection.
- Added red-first constructor boundary coverage plus success/failure public stage trace assertions.
- Updated `MigratedImporterBoundaryTests` with `TuitionsFeesIncomeImporter -> TuitionsFeesIncomeSeedPipeline`.
- Updated `AccountingSeedSupportBoundaryTests` so the shared helper remains report-neutral after adding tuition-fees-income.
- Added `accounting.tuitions_fees_income.import` 1.1.0 contract/narrative/changelog amendments.
- Added three-round PO/System Architecture/QA contract review and three-round Existing/Exploratory/QA gate artifacts for tuition-fees-income.
- Updated the Seed adoption plan, runtime test plan, handoff, and agent-effectiveness evaluation.

## Verification - 2026-04-28 Tuitions Fees Income

- Red-first: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter TuitionsFeesIncomeImporterFunctionalTests` failed before implementation because `TuitionsFeesIncomeImporter` still accepted `TrackedPipelineExecutor`.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter TuitionsFeesIncomeImporterFunctionalTests`: 4 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 6 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- Green: `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 49 passed, architecture 6 passed, integration 4 passed, unit 107 passed.
- Real W1 `財2-2` normalization: success true, 102 source rows, checksum `063854bd5033f235c5594db98fc0c0f10d54874f89a77751fba556a1bf76570d`.
- Real W1 `財2-2` JSON import: `success = true`, `sourceRowCount = 102`, `preparedRowCount = 102`, stage trace completed all seven public stages, database side effects false.
- Real W1 `財2-2` MSSQL insert: `success = true`, `committedRowCount = 102`, database side effects true.
- `verify_tuitions_fees_income_mssql_acceptance.py`: `success = true`, `databaseRowCount = 102`, `actualSeqRptNowValue = 102`, numeric sums matched for `TUITION_INCOME = 52780099`, `TOTAL_INCOME = 125190432`, and `INCOME_PERCENT = 4463.65`.
- Cleanup: re-ran `docker/accounting-import-mssql/run.sh`; report tables and `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to clean test baseline.

## Session - 2026-04-28 Cash Flows

- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Migrate W1 `財2-1` `cash-flows import` as the sixth Seed adapter-mode importer.

## Work Completed - 2026-04-28 Cash Flows

- Added `CashFlowsSeedPipeline` using `Infrastructure.Seed.DataPipeline`.
- Updated `CashFlowsImporter` so it no longer accepts the local `TrackedPipelineExecutor`.
- Reused `AccountingSeedPipelineSupport` for context, stage trace recording, legacy exception mapping, and Seed error mapping.
- Renamed the shared exception type from `CashFlowsImportException` to `AccountingImportException` so shared support remains report-neutral after cash-flow migration.
- Preserved existing cash-flow stages as the behavior source for header validation, one-row mapping, amount parsing, dry-run target behavior, write-plan shaping, persistence, and public CLI outcome projection.
- Added red-first constructor boundary coverage plus success/failure public stage trace assertions.
- Updated `MigratedImporterBoundaryTests` with `CashFlowsImporter -> CashFlowsSeedPipeline`.
- Updated `AccountingSeedSupportBoundaryTests` so the shared helper remains report-neutral after adding cash-flow.
- Added `accounting.cash_flows_statement.import` 3.3.0 contract/narrative/changelog amendments.
- Added three-round PO/System Architecture/QA contract review and three-round Existing/Exploratory/QA gate artifacts for cash-flow.
- Updated the Seed adoption plan, runtime test plan, handoff, and agent-effectiveness evaluation.

## Verification - 2026-04-28 Cash Flows

- Red-first: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter CashFlowsImporterFunctionalTests` failed before implementation because `CashFlowsImporter` still accepted `TrackedPipelineExecutor`.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter CashFlowsImporterFunctionalTests`: 5 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 6 passed.
- Green: `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests`: 5 passed.
- Green: `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 50 passed, architecture 6 passed, integration 4 passed, unit 107 passed.
- Real W1 `財2-1` normalization: success true, 102 source rows, checksum `c8deac2bfed266969b8bec6597caad1c9c0849f4c65c20708022602ffef9959e`.
- Real W1 `財2-1` JSON import: `success = true`, `sourceRowCount = 102`, `preparedRowCount = 102`, stage trace completed all seven public stages, database side effects false.
- Real W1 `財2-1` MSSQL insert: `success = true`, `committedRowCount = 102`, database side effects true.
- `verify_cash_flows_mssql_acceptance.py`: `success = true`, `databaseRowCount = 102`, `actualSeqRptNowValue = 102`, numeric sums matched for `AVAILABLE_FUNDS = 125279753`, `BUSINESS = 3630613`, `INVESTMENT = -9268768`, `FINANCING = -1376470`, `REMITTANCE_SPREAD = -10013`, and `TOTAL = -7024638`.
- Cleanup: re-ran `docker/accounting-import-mssql/run.sh`; report tables and `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to clean test baseline.
