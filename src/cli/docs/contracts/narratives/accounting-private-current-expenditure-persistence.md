# Accounting Private Current Expenditure Persistence Narrative

Document metadata:
- Version: 3.0.0
- Status: implemented
- Last updated: 2026-10-03
- Contract binding: `../accounting-private-current-expenditure-persistence.contract.yaml`
- Changelog:
  - 3.0.0 / 2026-10-03: Restore database-owned identity and independent acceptance; retract nonidentity fixture defect attribution.
  - 2.0.0 / 2026-10-02: Source-grain role, approved ToEven and transaction/schema correction before red-first.
  - 1.0.0 / 2026-04-24: Established report-specific persistence behavior for `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.

## Version 3.0.0

本版取代 2.0 的 key-minus-one 策略與當時的缺陷歸因；錯誤來自遺漏 identity 的驗收 schema。
目標 RPT_SEQ 由 DB identity 產生，DataTable 保留批內 placeholder，不從業務 key 推導。
SYS_SEQ 業務 key、容量與 materialization 防護保留。驗收依 [Identity 契約](accounting-identity-acceptance.md) 分開核 identity 與 SYS_SEQ，並以 identity fixture 驗證重複匯入與失敗回滾。

## Version 2.0.0

歷史紀錄：以下配號策略與缺陷歸因已被 3.0 取代，不是現行設計。

SQL的RPT_SEQ使用同一transaction配置的SEQ_RPT hex key減1，checked Int64→Int32且非負，修正每批0造成重複匯入碰撞。JSON／writeplan index保留，不引入MAX或第二allocator。sharedallocator容量風險另批處理，fake-key邊界不證明sharedallocator能力。

15欄NOT NULL；九字串長度依ERD，NT為SQL decimal(15,5)、EXPENDITURE_PERCENT為decimal(12,4)，DataModel/column保持CLR decimal。完整materialize後才bulk，後列長度或SQL寫入失敗須連同配號回滾。驗收需同來源兩輪中間不清表、逐14欄值／numeric sums／keys／SEQ與每列TRX_DATE。正式oracle需支援非零start及五位NT，不降精度比較。

## Version 1.0.0

This persistence contract maps W3 `財2-7` expanded expenditure write-plan rows into `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ`, `YEAR_TYPE`, and `EXPENDITURE_PERCENT` columns.

## Data Model Bindings

`PrivateCurrentExpenditureDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `CURRENT_EXPENDITURE_KEY`, `CURRENT_EXPENDITURE_SERIAL_KEY`, `YEAR`, `YEAR_TYPE`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `CURRENT_EXPENDITURE_TYPE`, `NT`, `EXPENDITURE_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`CURRENT_EXPENDITURE_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. Current version 3.0 keeps batch-local input placeholders; SQL Server generates the persisted identity independently.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive expected expanded `財2-7` rows, query `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `NT`, and `EXPENDITURE_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
