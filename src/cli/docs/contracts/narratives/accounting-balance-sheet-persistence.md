# Accounting Balance Sheet Persistence Narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-30
- Contract binding: `../accounting-balance-sheet-persistence.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-04-30: Bound `RPT_SEQ` as the first persistence data-model column from the HEIP ERD DDL.
  - 1.0.0 / 2026-04-23: Established report-specific persistence behavior for `ACCOUNTING_BALANCE_SHEET`.

## Version 1.1.0

`Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_BALANCE_SHEET.md` is the DDL source for container schema generation. The table includes `RPT_SEQ INT NOT NULL` as the first column, so `BalanceSheetDataModel`, `BalanceSheetDataTable`, MSSQL persistence, and acceptance comparisons must carry `RPT_SEQ`.

## Version 1.0.0

This persistence contract maps W1 `財2-3` write-plan rows into `ACCOUNTING_BALANCE_SHEET`. It follows the report-specific adapter pattern used by cash-flow and tuition-fees-income migrations.

## Data Model Bindings

`BalanceSheetDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `BALANCE_SHEET_KEY`, `BALANCE_SHEET_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `LIABILITIES`, `ASSETS`, `BALANCE_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`BALANCE_SHEET_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", count)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` comes from the write-plan row index.

## Acceptance Bindings

Final MSSQL acceptance must read the source XLSX directly, derive expected `財2-3` values, query `ACCOUNTING_BALANCE_SHEET`, compare ordered row values, compare numeric sums for `LIABILITIES`, `ASSETS`, `BALANCE_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
