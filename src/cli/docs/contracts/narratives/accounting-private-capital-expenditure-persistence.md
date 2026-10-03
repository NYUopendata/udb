# Accounting Private Capital Expenditure Persistence Narrative

Document metadata:
- Version: 3.0.0
- Status: implemented
- Last updated: 2026-10-03
- Contract binding: `../accounting-private-capital-expenditure-persistence.contract.yaml`
- Changelog:
  - 3.0.0 / 2026-10-03: Restore database-owned identity and independent acceptance; retract nonidentity fixture defect attribution.
  - 2.0.0 / 2026-10-02: Source-grain stage roles and explicit SQL allocation/schema amendment.
  - 1.0.0 / 2026-04-24: Established report-specific persistence behavior for `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`.

## Version 3.0.0

本版取代 2.0 的 key-minus-one 策略與當時的缺陷歸因；錯誤來自遺漏 identity 的驗收 schema。
目標 RPT_SEQ 由 DB identity 產生，DataTable 保留批內 placeholder，不從業務 key 推導。
SYS_SEQ 業務 key、容量與 materialization 防護保留。驗收依 [Identity 契約](accounting-identity-acceptance.md) 分開核 identity 與 SYS_SEQ，並以 identity fixture 驗證重複匯入與失敗回滾。

## Version 2.0.0

歷史紀錄：以下配號策略與缺陷歸因已被 3.0 取代，不是現行設計。

SQL RPT_SEQ is derived from the already allocated SEQ_RPT hexadecimal key minus one, checked first in Int64 and then nonnegative Int32. Zero, malformed and out-of-range allocation fail before bulk. Allocation, complete materialization, bulk and commit share one transaction. This deliberately corrects the legacy batch-local primary-key collision; it is not complete legacy equivalence. JSON/write-plan RPT_SEQ remains the zero-based batch-local index. Shared allocator capacity remains a separate deferred issue.

All fourteen columns are NOT NULL. Names, order, CLR types and nine string lengths follow the documented HEIP ERD; NT uses SQL decimal(15,5). DataTable materializes every row before bulk. Database schema evidence, rather than CLR decimal alone, proves SQL precision/scale.

Acceptance compares two imports without reset against cumulative source expectations, all thirteen non-clock fields, both numeric sums, keys, sequence and valid TRX_DATE. The independent oracle includes a nonzero RPT_SEQ offset and fifth-decimal projection. Late materialization and late bulk failures must preserve the full prior rows and sequence.

## Version 1.0.0

This persistence contract maps W3 `財2-8` expanded capital-expenditure write-plan rows into `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ`, `YEAR_TYPE`, and `CAPITAL_EXPENDITURE_TYPE` values exactly as legacy writes them.

## Data Model Bindings

`PrivateCapitalExpenditureDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `CAPITAL_EXPENDITURE_KEY`, `CAPITAL_EXPENDITURE_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `CAPITAL_EXPENDITURE_TYPE`, `NT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`CAPITAL_EXPENDITURE_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. Current version 3.0 keeps batch-local input placeholders; SQL Server generates the persisted identity independently.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive expected expanded `財2-8` rows, query `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`, compare ordered row values, compare numeric sums for `RPT_SEQ` and `NT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
