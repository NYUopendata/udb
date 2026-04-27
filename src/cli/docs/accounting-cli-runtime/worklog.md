# Accounting CLI Runtime Worklog

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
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
