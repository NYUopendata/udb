# ACCOUNTING_BALANCE_SHEET Test Plan

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.2.0 / 2026-04-28: Added Seed adapter-mode boundary, public stage trace, and fail-stop scenarios for W1 `財2-3`.
  - 1.1.0 / 2026-04-23: Marked test plan implemented after red-first, green, real workbook MSSQL acceptance, and numeric percent token alignment.
  - 1.0.0 / 2026-04-23: Established GWT and AAA cases for W1 `財2-3` migration.

## GWT Scenarios

- Given a `財2-3` source workbook that matches the approved balance-sheet report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財2-3` workbook, when the user requests a non-writing import, then the system produces reviewable balance-sheet rows without database side effects.
- Given legacy `財2-3` headers, when the report is imported, then the same business fields are recognized as in the legacy ImportExcel flow.
- Given a report missing required balance-sheet columns, when the report is imported, then it is rejected before writeable rows are produced.
- Given a report containing an invalid year, amount, or percent, when the report is imported, then it is rejected before writeable rows are produced.
- Given a spreadsheet numeric percent value is preserved by normalization, when the report is imported, then the same business percent value is stored.
- Given `balance-sheet import` is migrated to adapter mode, when the importer is constructed, then it no longer accepts the local legacy pipeline executor as an external dependency.
- Given a balance-sheet import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a balance-sheet workbook is missing the required assets header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and write stages do not run.
- Given accepted rows are committed to the report table, when keys are assigned, then each report row receives the legacy report key shape.
- Given a source workbook has been committed to the report table, when final acceptance runs, then every compared table value and every numeric column total matches the source-derived business data.

## AAA Test Cases

- Arrange a workbook using the current official `財2-3` normalized header vocabulary; Act import without writing; Assert accepted row count, year type, source type, school key, liabilities, assets, and percent.
- Arrange a workbook using legacy `財2-3` headers; Act import; Assert each legacy header maps to the equivalent balance-sheet business field.
- Arrange a workbook missing `資產金額`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook with accounting parentheses in numeric columns; Act import; Assert the amount value is negative.
- Arrange normalized percent header `負債占資產比率%`; Act import `25`; Assert stored percent is `25`.
- Arrange normalized percent header `負債占資產比率%`; Act import a spreadsheet numeric token representing `0.07`; Assert stored percent is `0.07`.
- Arrange legacy non-percent header `負債占資產比率`; Act import `0.25`; Assert stored percent is `25`.
- Arrange the balance-sheet importer after Seed adoption; Act inspect its public constructor boundary; Assert it does not accept `TrackedPipelineExecutor`.
- Arrange a valid normalized balance-sheet workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a balance-sheet workbook missing `資產金額`; Act import with the Seed adapter; Assert `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange source data and committed table rows for the same `財2-3` report; Act final acceptance; Assert row count, row values, numeric totals, and sequence position match.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_BALANCE_SHEET` table columns in order.
- DataTable column names must equal the target table columns in order.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
- `MigratedImporterBoundaryTests` must list `BalanceSheetImporter -> BalanceSheetSeedPipeline` while adapter mode is active.
