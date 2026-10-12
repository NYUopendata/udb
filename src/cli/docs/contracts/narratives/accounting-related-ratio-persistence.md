# Accounting Related Ratio Persistence Narrative

Document metadata:
- Version: 3.0.0
- Status: implemented
- Last updated: 2026-10-03
- Contract binding: `../accounting-related-ratio-persistence.contract.yaml`
- Changelog:
  - 3.0.0 / 2026-10-03: Restore database-owned identity and independent acceptance; retract nonidentity fixture defect attribution.
  - 2.0.0 / 2026-10-02: Correct repeated-import primary-key allocation and align materialization constraints before implementation.
  - 1.0.0 / 2026-04-23: Established report-specific persistence behavior for `ACCOUNTING_RELATED_RATIO`.

## Version 3.0.0

本版取代 2.0 的 key-minus-one 策略與當時的缺陷歸因；錯誤來自遺漏 identity 的驗收 schema。
目標 RPT_SEQ 由 DB identity 產生，DataTable 保留批內 placeholder，不從業務 key 推導。
SYS_SEQ 業務 key、容量與 materialization 防護保留。驗收依 [Identity 契約](accounting-identity-acceptance.md) 分開核 identity 與 SYS_SEQ，並以 identity fixture 驗證重複匯入與失敗回滾。

## Version 2.0.0

歷史紀錄：以下配號策略與缺陷歸因已被 3.0 取代，不是現行設計。

真實來源在隔離 ERD-backed DB 第一輪184列通過，第二輪因 RPT_SEQ 重複失敗；這是既有缺陷，不以 legacy 每批0作為正確性基準。SQL adapter 改以同交易配置的 SEQ_RPT 十六進位 key 減1作為 RPT_SEQ；先 Int64 計算，再 checked Int32 並拒絕負值。JSON／write plan 的 batch-local index 不變，不使用 MAX 或另一套 allocator。

DataTable 十三欄依 ERD 全部 NOT NULL，字串 MaxLength 與 DDL 對齊；decimal 對應 SQL decimal(15,5)，不在本次改寫既有百分比 rounding。完整 materialize 後才 BulkInsert；任何 materialization、bulk 或序號容量失敗必須連同 key allocation 回滾。測試涵蓋非零起點、Int32 邊界、後列失敗及真實資料庫 bulk collision。

完成 gate 包含同來源兩輪不清表匯入、全欄／numeric／key／sequence 比對，及實際交易回滾。正式資料库不寫入；本地 references 來自既有正式 snapshot，target schema 來自文件化 ERD，兩者 provenance 分列。尚未完成不得 sign off。

## Version 1.0.0

This persistence contract maps W2 `財1-5` expanded ratio write-plan rows into `ACCOUNTING_RELATED_RATIO`. It follows the report-specific adapter pattern used by the completed accounting migrations while preserving the table's `RPT_SEQ` column.

## Data Model Bindings

`RelatedRatioDataModel` public constructor parameters must match the table columns exactly: `RPT_SEQ`, `RELATED_RATIO_KEY`, `RELATED_RATIO_SERIAL_KEY`, `YEAR`, `DATA_SOURCE`, `UNIVERSITY_KEY`, `RATIO_TYPE`, `ACCOUNTING_PERCENT`, `HAVE_DATA`, `ACTIVE`, `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`.

`RELATED_RATIO_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", expandedRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. Current version 3.0 keeps batch-local input placeholders; SQL Server generates the persisted identity independently.

## Acceptance Bindings

Final MSSQL acceptance must read the source XLSX directly, derive expected expanded `財1-5` rows, query `ACCOUNTING_RELATED_RATIO`, compare ordered row values, compare numeric sums for `RPT_SEQ` and `ACCOUNTING_PERCENT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.
