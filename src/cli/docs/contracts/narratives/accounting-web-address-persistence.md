# Accounting Web Address Persistence Narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-30
- Contract binding: `../accounting-web-address-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established report-specific persistence behavior for `ACCOUNTING_WEB_ADDRESS`.
  - 1.1.0 / 2026-04-30: Clarified that `YEAR` is required because HEIP ERD defines `ACCOUNTING_WEB_ADDRESS.YEAR` as `INT NOT NULL`.

## Version 1.1.0

`YEAR` is required in the DataModel and DataTable shape. Missing year values must fail before MSSQL persistence because the container schema is now rendered from the HEIP ERD `CREATE TABLE` block.

## Version 1.0.0

This persistence contract maps shared web-address write-plan rows into `ACCOUNTING_WEB_ADDRESS`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ` column.

## Data Model Bindings

`WebAddressDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `WEB_ADDRESS_KEY`, `WEB_ADDRESS_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `WEB_ADDRESS`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`WEB_ADDRESS_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", count)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered source row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read each source XLSX directly, derive expected web-address rows, query `ACCOUNTING_WEB_ADDRESS`, compare ordered row values, compare generated `RPT_SEQ` totals, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
