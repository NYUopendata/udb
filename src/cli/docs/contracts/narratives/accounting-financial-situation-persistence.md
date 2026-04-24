# Accounting Financial Situation Persistence Narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-financial-situation-persistence.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-04-24: Amended and implemented persistence bindings for existing-year update, LOG snapshot, and inserted-versus-updated result reporting.
  - 1.0.0 / 2026-04-24: Established and implemented report-specific persistence behavior for `ACCOUNTING_FINANCIAL_SITUATION`.

## Version 1.1.0

This contract revision keeps the existing insert path for new `財1-6` rows and adds an existing-record update path for already-imported annual findings. The matching identity is `(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)`.

When a matching row already exists, the importer must not allocate a new `FINANCIAL_SITUATION_KEY`. Instead it must:

1. Copy the existing main-table row into `ACCOUNTING_FINANCIAL_SITUATION_LOG`.
2. Preserve the old `FINANCIAL_SITUATION_SERIAL_KEY` value in the LOG row.
3. Update the main-table row in place.
4. Increase `FINANCIAL_SITUATION_SERIAL_KEY` by one on the main-table row.
5. Update only `RESULT`, `COMMENT`, and `TRX_DATE` on the main-table row.

New rows still use `ISysSequenceService.GetsysKey("SEQ_RPT", insertRowCount)` and keep `FINANCIAL_SITUATION_SERIAL_KEY = 1`.

`FinancialSituationPersistenceResult` must expose inserted-versus-updated counts so acceptance can distinguish the two paths without inferring them from `CommittedRowCount`.

## Version 1.0.0

This persistence contract maps W2 `財1-6-113` and `財1-6-114` expanded write-plan rows into `ACCOUNTING_FINANCIAL_SITUATION`. It preserves the table's `RPT_SEQ` column, legacy key allocation, nullable text columns, and `ACTIVE = T`.

## Data Model Bindings

`FinancialSituationDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `FINANCIAL_SITUATION_KEY`, `FINANCIAL_SITUATION_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `AUDIT_RANGE`, `SITUATION`, `FACTOR`, `COUNT`, `RESULT`, `COMMENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`FINANCIAL_SITUATION_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. `RPT_SEQ` follows the ordered expanded row index for the committed batch.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive the expected expanded `財1-6` rows, query `ACCOUNTING_FINANCIAL_SITUATION`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.

For existing-year update acceptance, the verifier must additionally confirm that:

- main-table rows keep their original `FINANCIAL_SITUATION_KEY`,
- updated rows have `FINANCIAL_SITUATION_SERIAL_KEY > 1`,
- `ACCOUNTING_FINANCIAL_SITUATION_LOG` receives one snapshot row per updated business row,
- snapshot rows preserve the old serial value and pre-update business text,
- `SEQ_RPT.NOW_VALUE` does not advance for update-only imports.

For new-year insert acceptance, the existing insert rules remain unchanged: new keys are allocated, `FINANCIAL_SITUATION_SERIAL_KEY = 1`, no LOG rows are written, and `SEQ_RPT.NOW_VALUE` advances by the inserted row count.
