# Accounting Private Capital Expenditure Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-private-capital-expenditure-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established report-specific persistence behavior for `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`.

## Version 1.0.0

This persistence contract maps W3 `財2-8` expanded capital-expenditure write-plan rows into `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ`, `YEAR_TYPE`, and `CAPITAL_EXPENDITURE_TYPE` values exactly as legacy writes them.

## Data Model Bindings

`PrivateCapitalExpenditureDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `CAPITAL_EXPENDITURE_KEY`, `CAPITAL_EXPENDITURE_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `CAPITAL_EXPENDITURE_TYPE`, `NT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`CAPITAL_EXPENDITURE_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered expanded row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive expected expanded `財2-8` rows, query `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`, compare ordered row values, compare numeric sums for `RPT_SEQ` and `NT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
