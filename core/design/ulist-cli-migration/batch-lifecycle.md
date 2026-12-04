# 指定批次移除與公開（I43）

## Outcome

新增兩個獨立命令，整批以BATCH_ID定位，不再要求重複輸入年度／學期／section。範圍從ULIST_IMPORT_BATCH取得，包含該批次全部來源。正式資料庫本輪未存取、未變更；所有寫入驗收只使用隔離容器。

```sh
ulist remove --batch batch-id --mode preview --connection-env ULIST_TEST_CONNECTION
ulist remove --batch batch-id --mode commit --connection-env ULIST_TEST_CONNECTION --operation 7c58bb72-d5bc-4205-a84b-ea96dcb3ad4f
ulist approve --batch batch-id --mode preview --connection-env ULIST_TEST_CONNECTION
ulist approve --batch batch-id --mode commit --connection-env ULIST_TEST_CONNECTION --operation 86f7d5b7-20c8-4605-b770-f154685db73b
```

`--operation`可省略，由CLI產生GUID並輸出；需要可重現的操作識別時預先指定。每次新操作使用新GUID，重試原操作使用同一GUID。preview不寫業務或持久化ledger，commit仍會重新讀取當時資料，preview不是內容鎖定。

## 公開範圍

使用者已核定：正常業務資料與教師整理資料公開；WRONG、匯入錯誤及專長檢核維持原狀。

- 依ROW_MAP處理12張正常匯入表：學校、沿革、校區、行政單位、學院、學系、院系關係、學制、教師及三路教師聘任關係。
- 依material operation及來源選定關係，處理本批**目前選定**的SYS_RPT_TEACHER_QUERY；不公開已被替換的歷史投影。尚未產製教師整理資料時，只公開正常匯入資料；日後產製仍以N開始，可再次approve。
- 只將ACTIVE=N改為Y，既有Y不再改寫。同步更新TRX_DATE及Robot操作欄位，資料庫登入身分另外保存在操作收據表。
- 不改CHECK_STATUS，不改4張WRONG、SBR_IMPORT_ERROR、QC_TEACHER_EXPERTISE、QCT_EXPERTISE_ERROR，也不把其他批次改為N。公開不改變IMPORT_SELECTION，不代表全部品質問題已解決。
- 已被替換但尚未移除的批次仍可明確指定公開；因此操作前應查看preview。CLI不擅自替使用者選批次或停止其他公開資料。

## 移除範圍與歷史證據

remove實際刪除ROW_MAP所屬17張匯入目標表資料（包含WRONG及SBR），並刪除本批所有material／expertise operation對照的教師整理列及QC列。同步清除指向本批的IMPORT_SELECTION，以及指向本批material operation的選定關係；不自動回選前一批。其他批次與人工列保持原狀。

原BATCH、ROW_MAP、SOURCE_RESULT、ISSUE、下游operation／row map／報告archive保留為歷史證據，**不再表示存活業務列**。新增ULIST_BATCH_OPERATION的remove收據即為移除標記；不可手動刪除該標記，避免重用失效批次。

已移除批次不可approve或以原BatchId重新import；import／material／expertise的收據恢復亦先拒絕已移除批次。下游新查詢因selection已解除而拒絕。重新匯入必須建立新BatchId。既有檔案報告不會從檔案系統刪除。

批次外若有已知一覽表邏輯關聯（含人工QC、QCT錯誤、教師整理列或聘任關係）引用待刪資料，整筆拒絕，不能擅自擴大刪除範圍。實體FK也不繞過。此檢查涵蓋本CLI已盤點的19張業務目標及QCT，並非聲稱已掃描所有外部系統的未宣告關聯；部署新相依表時須同步維護關聯檢查。

## 持久化與交易

[002-create-batch-operation.sql](../../operations/database/ulist/002-create-batch-operation.sql)新增操作稽核表，原三張核心表欄位不變。

| 欄位 | 型別 | 用途 |
|---|---|---|
| OPERATION_ID | uniqueidentifier，PK | 重試／查詢原操作識別 |
| BATCH_ID | nvarchar(128)，BIN2、FK | 所屬批次，大小寫區分 |
| ACTION | varchar(7) | remove或approve，CHECK限制 |
| RECEIPT_JSON | nvarchar(max) | 範圍、各表列數、提交狀態，ISJSON限制 |
| COMMITTED_AT_UTC | datetimeoffset | 資料庫UTC提交時間 |
| DATABASE_LOGIN | nvarchar(128) | ORIGINAL_LOGIN稽核身分 |

新CLI的import／material／expertise重送保護也使用此表，因此部署新版前須安裝002及既有必要ledger。CLI不自動執行DDL。建表腳本同名物件存在即拒絕，不DROP或ALTER；容器loader直接使用同一份DDL。

同一Serializable交易使用既有Ulist.Import.Commit.v1鎖，與匯入、教師整理及專長比較提交互斥。資料修改、解除selection及操作收據共同提交。批次對照中的表名／鍵欄位必須符合固定白名單；資料值參數化。缺失、重複實體鍵及跨批共用鍵拒絕操作。刪除依子表至父表順序進行，失敗全部回滾。

退出碼：0完成／預覽／重播，3參數錯誤，4資料庫或執行失敗（提交不明時Committed=null），6批次不存在／已移除／operation衝突。SQL拒絕另附SqlErrorNumber：51050共用鍵、51051目標缺失／歧義、51052批次外引用。

原operation重送只回傳原收據，Replayed=true，不重寫資料。此收據描述原操作，不保證之後沒有其他操作，例如公開後又移除。使用新operation重複approve只改仍為N的列；已移除批次再remove回AlreadyRemoved且不再寫入。提交時斷線會以新連線讀持久化收據；無法確認時回CommitOutcomeUnknown及原OperationId，以相同GUID重試。

## Verification Surface

- 一般測試：命令help、必要參數、未知／重複參數、非法批次與operation，不洩漏連線內容。
- 新容器實測：preview全庫hash不變；正常表／選定投影公開；歷史投影、其他批次、錯誤及人工檢核狀態保持原狀。
- 刪除涵蓋基礎表、衍生資料、選定關係、保留歷史證據與封鎖重匯；大小寫批次隔離、未知批次及跨命令operation衝突。
- 中途故障全庫回滾；批次外人工引用拒絕；損毀對照拒絕；並行刪除／公開無殘留；真正CLI程序執行及提交前／回應後／回應後無法重連三種網路故障。
- 精確測試結果與限制見[I43證據](evidence/implementation-batch-lifecycle-i43.json)。不以合成資料測試取代最新原始資料全量回放。

## Constraints、Boundaries

只操作本工作樹的獨立一覽表CLI、容器初始化與相關文件。正式DB仍只允許唯讀schema／核定基準；本批未連正式DB。不修改資訊公開CLI、既有匯入品質規則、錯誤表設計或三組擱置規則，不寄信。

## Iteration Policy、Blocked Stop Condition

失敗保留容器測試log／TRX，區分實作錯誤與資料衝突，修正後建立新容器重驗。無法確認容器身分、必要schema／所有權缺漏或存在未核定批次外引用時，停止相依寫入並回報原因，不改動正式庫或自行擴大範圍。完成邊界更新worklog、handoff、進度及atomic commit。

## 2026-11-03 僅安裝匯入模組的批次移除

正式高教批次remove preview回SQL 208，未提交變更。根因為未安裝教師整理及專長比較ledger，但生命週期命令無條件引用兩模組的表。修正為完整模組全數缺席時不讀取其不存在的ledger；部分表缺席則以IncompleteOptionalBatchLedger拒絕，不視為未啟用。已存在的正常、WRONG、QC、教師整理與人工QCT業務表之外部引用檢查仍保留，不因缺少ledger擴大刪除範圍。

新增隔離資料庫測試覆蓋兩模組全缺席的remove/approve、缺少模組仍阻止人工QCT引用、部分安裝拒絕；全模組存在時原有刪除與衍生資料測試繼續適用。正式刪除依使用者明示要求，高教及技專目前115/1/FIRST各自預覽及提交，歷史收據與來源檔案保留。實際結果以plan-work批次移除紀錄為準。
