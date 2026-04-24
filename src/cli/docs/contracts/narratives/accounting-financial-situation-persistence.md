# Accounting Financial Situation Persistence Narrative

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-financial-situation-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established and implemented report-specific persistence behavior for `ACCOUNTING_FINANCIAL_SITUATION`.

## Version 1.0.0

This persistence contract maps W2 `財1-6-113` and `財1-6-114` expanded write-plan rows into `ACCOUNTING_FINANCIAL_SITUATION`. It preserves the table's `RPT_SEQ` column, legacy key allocation, nullable text columns, and `ACTIVE = T`.

## Data Model Bindings

`FinancialSituationDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `FINANCIAL_SITUATION_KEY`, `FINANCIAL_SITUATION_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `AUDIT_RANGE`, `SITUATION`, `FACTOR`, `COUNT`, `RESULT`, `COMMENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`FINANCIAL_SITUATION_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered expanded row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive the expected expanded `財1-6` rows, query `ACCOUNTING_FINANCIAL_SITUATION`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
