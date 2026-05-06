# Accounting Balance Of Payments Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-balance-of-payments-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established report-specific persistence behavior for `ACCOUNTING_BALANCE_OF_PAYMENTS`.

## Version 1.0.0

This persistence contract maps W3 `財2-10` write-plan rows into `ACCOUNTING_BALANCE_OF_PAYMENTS`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ`, `BALANCE_PAYMENTS_KEY`, and the four balance numeric columns exactly as legacy writes them.

## Data Model Bindings

`BalanceOfPaymentsDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `BALANCE_PAYMENTS_KEY`, `BALANCE_PAYMENTS_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, `TRX_USER_SERIAL_KEY`, and `ACCUMULATED_PROFIT_AND_LOSS`.

`BALANCE_PAYMENTS_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", sourceRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered source row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive expected `財2-10` rows, query `ACCOUNTING_BALANCE_OF_PAYMENTS`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
