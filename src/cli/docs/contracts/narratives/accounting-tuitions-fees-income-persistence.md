# Accounting Tuitions Fees Income Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-tuitions-fees-income-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established report-specific persistence behavior for `ACCOUNTING_TUITIONS_FEES_INCOME`.

## Version 1.0.0

This persistence contract maps W1 `財2-2` write-plan rows into `ACCOUNTING_TUITIONS_FEES_INCOME`. It follows the cash-flow persistence port pattern while keeping a report-specific data model and adapter.

## Data Model Bindings

`TuitionsFeesIncomeDataModel` public constructor parameters must match the table columns exactly: `INCOME_KEY`, `INCOME_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `TUITION_INCOME`, `TOTAL_INCOME`, `INCOME_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`INCOME_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", count)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `INCOME_SERIAL_KEY`, `HAVE_DATA`, `ACTIVE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY` keep the legacy fixed values.

## Adapter Bindings

The JSON adapter writes a report-specific artifact and has no database side effects. The MSSQL adapter bulk inserts into `dbo.ACCOUNTING_TUITIONS_FEES_INCOME` inside the shared accounting DB context transaction.

## Acceptance Bindings

Final MSSQL acceptance must read the source XLSX directly, derive expected `財2-2` values, query `ACCOUNTING_TUITIONS_FEES_INCOME`, compare ordered row values, compare numeric sums for `TUITION_INCOME`, `TOTAL_INCOME`, `INCOME_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.

