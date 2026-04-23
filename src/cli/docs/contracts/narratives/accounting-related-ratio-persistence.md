# Accounting Related Ratio Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-related-ratio-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established report-specific persistence behavior for `ACCOUNTING_RELATED_RATIO`.

## Version 1.0.0

This persistence contract maps W2 `財1-5` expanded ratio write-plan rows into `ACCOUNTING_RELATED_RATIO`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ` column.

## Data Model Bindings

`RelatedRatioDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `RELATED_RATIO_KEY`, `RELATED_RATIO_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `RATIO_TYPE`, `ACCOUNTING_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`RELATED_RATIO_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered expanded row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the source XLSX directly, derive expected expanded `財1-5` rows, query `ACCOUNTING_RELATED_RATIO`, compare ordered row values, compare numeric sums for `RPT_SEQ` and `ACCOUNTING_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
