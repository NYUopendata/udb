# Accounting Private All Incomes Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: approved
- Last updated: 2026-04-24
- Contract binding: `../accounting-private-all-incomes-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established report-specific persistence behavior for `ACCOUNTING_PRIVATE_ALL_INCOMES`.

## Version 1.0.0

This persistence contract maps W3 `財2-6` expanded income write-plan rows into `ACCOUNTING_PRIVATE_ALL_INCOMES`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ`, `YEAR_TYPE`, and `INCOMES_PERCENT` columns.

## Data Model Bindings

`PrivateAllIncomesDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `PRIVATE_ALL_INCOMES_KEY`, `PRIVATE_ALL_INCOMES_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `INCOMES_TYPE`, `NT`, `INCOMES_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`PRIVATE_ALL_INCOMES_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered expanded row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive expected expanded `財2-6` rows, query `ACCOUNTING_PRIVATE_ALL_INCOMES`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `NT`, and `INCOMES_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
