# 一覽表批次管理核心：建表與持久化作業

本版依使用者確認保留原三表設計，SELECTION仍保存年度、學期、section與來源。這是持久化資料表，不是暫存表；CLI程序結束或重新連線後，批次、選定關係及資料列對照仍保存在同一資料庫。

## 建表產物與範圍

- [001-create-import-batch-core.sql](001-create-import-batch-core.sql)：建立三張核心表，共22欄；三表在同一交易建立，執行失敗時回滾。
- [verify-import-batch-core.sql](verify-import-batch-core.sql)：唯讀檢視資料庫名稱、欄位、PK、FK及停用／信任狀態，不讀收據、報告內容或業務資料。
- 目前沒有在正式資料庫執行建表。本階段所有DDL／資料庫功能驗收只在隔離容器；正式庫仍只允許唯讀schema／核定基準查詢。
- 本次只建立批次管理核心，未變更SBR_IMPORT_ERROR、ULIST_IMPORT_ISSUE、SOURCE_RESULT或既有業務表。錯誤表整併尚未決定。

## 表與關係

| 表 | 主鍵 | 用途 |
|---|---|---|
| ULIST_IMPORT_BATCH | BATCH_ID | 批次範圍、輸入／請求指紋、收據、報告ZIP及提交時間 |
| ULIST_IMPORT_SELECTION | YEAR, SEMESTER, SECTION, PROVIDER | 每個範圍目前選定的批次 |
| ULIST_IMPORT_ROW_MAP | BATCH_ID, TARGET_TABLE, TARGET_KEY | 本批實際寫入的目標表／鍵與來源列對照 |

SELECTION與ROW_MAP的BATCH_ID皆有FK指向BATCH，沒有CASCADE DELETE／UPDATE。BATCH_ID三處保留Latin1_General_100_BIN2；大小寫不同的批次識別碼不合併。目標業務表不新增BATCH_ID；ROW_MAP的TARGET_TABLE／KEY_COLUMN／TARGET_KEY是跨表邏輯對應，沒有指向多種業務表的實體FK。

SELECTION與BATCH重複的年度、學期、section沿用目前設計。PK只保證每個範圍最多一筆選定記錄，FK只保證批次存在；兩表範圍一致性由現有CLI交易流程核對，**本版不新增複合FK或其他業務約束**。

## 安裝步驟

1. 明確選定已獲授權的目標資料庫，以獨立連線執行；不要放在既有外層交易中。本版腳本不含USE、不含連線資訊、不替操作者選資料庫。
2. 先執行唯讀檢視SQL。三張同名物件皆不存在時，執行001建表腳本。任何同名物件已存在（含非table物件）都停止，回51041；不DROP、不ALTER、不自動略過或聲稱schema相容。
3. 執行唯讀檢視SQL核對三表22欄、三個PK、兩個啟用且可信任的FK，刪除／更新動作均為NO_ACTION。另記錄commit、建表檔SHA-256、執行時間與目標資料庫名稱。
4. 若已有相容的三表，可直接沿用；若不相容或只存在部分物件，先盤點差異，再準備獨立遷移。不得刪除既有批次資料後重建。
5. 目前CLI完整import另外使用SOURCE_RESULT與ISSUE保存來源處置／問題；只安裝本三表不代表所有命令的相依schema已備齊。容器仍保留原有兩張明細表及其他命令ledger，沒有藉此核定新的正式錯誤表設計。

## 持久化標準作業

- `import --mode commit`由同一交易寫入批次主檔、業務資料、ROW_MAP、來源結果及問題，再更新各來源的SELECTION。任何失敗共同回滾，禁止人工先切SELECTION再補資料。
- 相同BatchId與相同請求重送讀既有收據，不重複插入；同BatchId內容不同拒絕。更換輸入內容採新BatchId。
- 同年度／學期／section／來源的修訂，透過`--replace-batch`明示取代；只更新選定關係，保留舊批次、對照及歷史資料。不同年度或來源互不取代。
- 下游命令依SELECTION確認本批仍被選定，並由ROW_MAP限縮資料範圍；不只按校名、外部教師ID或日期猜測批次。
- SELECTION不是公開狀態。匯入仍保持原本ACTIVE設定；I43新增`approve`／`remove`，操作規則見[批次生命週期](../../../design/ulist-cli-migration/batch-lifecycle.md)。
- 備份／還原必須保持業務資料、批次核心、來源明細及下游operation ledger一致；不能單獨清空ROW_MAP或REPORT_ARCHIVE。來源套件與provenance仍需保存，拒絕列原值不是全部存於這三表。

## 容器驗證

[容器loader](../../../../docker/ulist-import-mssql/import_ledger_schema.py)以本SQL為核心建表來源，逐字核對核心DDL與既有02-import-ledger.sql相同，再載入舊有兩張明細DDL。完整與全量匯入runner均使用此入口，避免正式設計與容器定義各自漂移。

[容器runner](../../../../docker/ulist-import-mssql/test-full-schema.py)先驗證容器身份、loopback埠及隔離標記，測試建立首表後故障必須回滾，以及同名衝突物件必須保持原狀；再真正使用本SQL初始化並執行整合測試。[核心驗收](../../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportBatchCoreSchemaTests.cs)驗證重新連線後資料仍存在、重跑安裝不改既有資料、複合主鍵、非cascade FK與孤兒／重複選定關係拒絕。

I42實測：463一般／103容器測試通過，唯讀檢視SQL實跑為22欄、8個主鍵欄位及2個FK；兩個安裝故障情境均符合預期，容器已移除。[驗收證據](../../../design/ulist-cli-migration/evidence/implementation-batch-core-i42.json)。正式庫未執行建表。

## I43操作紀錄擴充

新版需另外安裝[002-create-batch-operation.sql](002-create-batch-operation.sql)，新增ULIST_BATCH_OPERATION六欄及非cascade批次FK；原三表不變。此表保存remove／approve操作收據與登入身分，remove收據亦為永久移除標記，禁止人工清除後重用BatchId。新版import／material／expertise的收據恢復會先查移除標記，因此升級CLI前須先完成此相依schema。

remove刪除業務及本批衍生列，保留核心／來源／操作／對照與報告作為歷史證據；ROW_MAP於移除後不再表示目標列仍存在。備份需包含新操作表。實際部署仍須遵守正式庫唯讀限制，本輪只在容器安裝驗證，沒有自動執行正式DDL。
