# Accounting Financial Situation Persistence Narrative

Document metadata:
- Version: 2.2.0
- Status: implemented
- Last updated: 2026-10-03
- Contract binding: `../accounting-financial-situation-persistence.contract.yaml`
- Changelog:
  - 2.2.0 / 2026-10-03: Database-owned identity and pre-import-state upsert acceptance; runtime unchanged.
  - 2.1.1 / 2026-10-02: Reject Int32 serial overflow before any bulk write.
  - 2.1.0 / 2026-10-02: Match documented schema and materialize all mixed writes before first bulk.
  - 2.0.1 / 2026-10-02: Preserve existing varchar TRX_DATE exactly in query projection and LOG snapshots.
  - 1.1.0 / 2026-04-24: Amended and implemented persistence bindings for existing-year update, LOG snapshot, and inserted-versus-updated result reporting.
  - 1.0.0 / 2026-04-24: Established and implemented report-specific persistence behavior for `ACCOUNTING_FINANCIAL_SITUATION`.

## Version 2.2.0

主表 RPT_SEQ 由資料庫 IDENTITY 產生，輸入仍保留批內placeholder；更新保留舊identity。LOG依明示schema保存舊RPT_SEQ或產生獨立identity，不假設兩者相同。2.0所述ERD未列identity不是正式schema證明。
永久驗收改用 [Financial identity 驗收契約](accounting-financial-identity-acceptance.md) 的匯入前全狀態與Excel推導，核對新增、舊值LOG、主表保留欄、日期與numeric sums。CLI v3不再沿用v2的insert/update推測參數。離線假設不升格為正式metadata或整體SOP完成。

## Version 2.1.1

既有版本號遞增使用 checked Int32。2147483646 可更新為 2147483647，後者再更新必須失敗，不可繞回負值。所有更新版本號在第一次 bulk 前驗證；混合新增與更新若版本超界，已配置的 SYS_SEQ 也隨 transaction 回滾。查詢條件、原 serial 的 optimistic WHERE 與 LOG 原值均不變。真 SQL 測試使用自建唯一資料庫，成功以另開連線驗證 durable commit，失敗確認零 bulk 與完整狀態不變。

## Version 2.1.0

主表17欄與LOG18欄依documented ERD約束長度、欄序、型別與可空性，只有FACTOR／RESULT／COMMENT可空，AUDIT_RANGE不可空。先完整準備與驗證所有新增列、更新前LOG及更新後主表列，之後才依既有insert→log→update順序寫入。後段失敗時所有資料與配號在同一transaction回滾，update-only不配置新key。資料不截斷，不改school-group matching／固定欄值／來源解析。SQL varchar byte容量仍由DB強制，DataTable長度限制不替代SQL encoding檢查。

## Version 2.0.1

使用者核准修正日期投影。主表TRX_DATE為varchar(19)，查詢回傳其原始字串，LOG保存更新前的同一值；不得以日期style重轉字串、截斷修補或擴大LOG欄位。新增／更新的日期仍由原clock格式產生，YEAR＋UNIVERSITY_KEY／ACTIVE=N條件與其他欄位不變。本版不處理DataTable schema enforcement與MT01，不代表完整SOP結案。

## Version 2.0.0

本版依2026-10-02使用者裁定保留已存在的CLI行為，修正舊契約偏差，未修改persistence runtime。以YEAR與UNIVERSITY_KEY分組，查詢全部ACTIVE=N既有列。有任一既有列時，incoming第一列RESULT／COMMENT套用至整組既有列；先保留舊值於LOG，再更新文字、serial及TRX_DATE。其餘欄位不变。無既有列時才插入incoming整組並配置SEQ_RPT；新列ACTIVE=N。RPT_SEQ維持incoming batch-local index，documented ERD無主鍵／identity，不套用其他報表的key減一策略。

四欄match key、ACTIVE=T以及Find方法的1.1描述已由本版取代。歷史版本不能作目前SQL或驗收基準。PreparedRowCount與CommittedRowCount仍回報incoming計畫筆數；UpdatedRowCount回報實際既有列數，兩者在school-level update可不同，屬保留行為。

本批驗收涵蓋W2兩年度及W4私校profile，同來源兩輪main／log全欄、numeric sums、keys、serial、SEQ及日期。既有寬鬆DataTable和AUDIT_RANGE可空annotation不等於ERD已放寬；schema enforcement差距留待獨立修訂及red-first，不以本批角色驗證關閉MT01。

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

`FINANCIAL_SITUATION_KEY` comes from `ISysSequenceService.GetsysKey("SEQ_RPT", insertRowCount)`, using the same 12-character uppercase hexadecimal format as ImportExcel. The input `RPT_SEQ` is a placeholder; the identity destination owns its persisted value.

## Acceptance Bindings

Final MSSQL acceptance must read the normalized workbook consumed by the CLI, derive the expected expanded `財1-6` rows, query `ACCOUNTING_FINANCIAL_SITUATION`, compare ordered row values, compare numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`, and verify `SYS_SEQ.SEQ_RPT.NOW_VALUE`.

For existing-year update acceptance, the verifier must additionally confirm that:

- main-table rows keep their original `FINANCIAL_SITUATION_KEY`,
- updated rows have `FINANCIAL_SITUATION_SERIAL_KEY > 1`,
- `ACCOUNTING_FINANCIAL_SITUATION_LOG` receives one snapshot row per updated business row,
- snapshot rows preserve the old serial value and pre-update business text,
- `SEQ_RPT.NOW_VALUE` does not advance for update-only imports.

For new-year insert acceptance, the existing insert rules remain unchanged: new keys are allocated, `FINANCIAL_SITUATION_SERIAL_KEY = 1`, no LOG rows are written, and `SEQ_RPT.NOW_VALUE` advances by the inserted row count.
