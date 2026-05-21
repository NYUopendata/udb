# ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE Test Plan

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.2.0 / 2026-04-28: Added Seed adapter-mode boundary, stage trace, and fail-stop scenarios for W3 `財2-7`.
  - 1.1.0 / 2026-04-24: Marked test plan implemented after red-first, green tests, normalized-workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for W3 `財2-7` migration.

## GWT Scenarios

- Given a W3 `財2-7` source workbook that matches the approved private current-expenditure report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財2-7` workbook, when the user requests a non-writing import, then the system produces ten reviewable expenditure rows for each source school row without database side effects.
- Given legacy `財2-7` grouped headers, when the report is imported, then the same expenditure types are recognized as in the legacy ImportExcel flow.
- Given a report missing school code, year, or a required amount/percent column, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted expanded rows are committed to the report table, when keys are assigned, then each expanded row receives the legacy report key shape and ordered `RPT_SEQ`.
- Given a normalized workbook has been committed to the report table, when final acceptance runs, then every compared expanded table value and every numeric column total matches the source-derived business data.
- Given `private-current-expenditure import` is migrated to Seed adapter mode, when the importer is inspected, then it does not accept the local legacy `TrackedPipelineExecutor`.
- Given `private-current-expenditure import` runs through Seed adapter mode, when all stages succeed, then the public CLI `StageTrace` remains the existing seven-stage order.
- Given a `財2-7` workbook is missing a required amount or percent header, when Seed adapter validation fails, then public traces stop after `ReadSource` and no write stage runs.

## AAA Test Cases

- Arrange a workbook using the current official `財2-7` normalized header vocabulary; Act import without writing; Assert one source row expands to `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, and `TOTAL`.
- Arrange a workbook using a file name that matches private-school legacy naming; Act import; Assert `YEAR_TYPE` resolves to `SY`.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing one required percent column; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange amount and percent cells with normalized numeric values; Act import; Assert stored values preserve worksheet business values.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for `財2-7`; Act final acceptance; Assert source row count, expanded row count, row values, numeric totals, and sequence position match.
- Arrange the private-current-expenditure importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized `財2-7` workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a `財2-7` workbook missing `合計%`; Act import with the Seed adapter; Assert `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
- `MigratedImporterBoundaryTests` must include `PrivateCurrentExpenditureImporter -> PrivateCurrentExpenditureSeedPipeline` until all importers migrate.
- `AccountingSeedSupportBoundaryTests` must keep the shared helper free of `PrivateCurrentExpenditure` report-specific references.
