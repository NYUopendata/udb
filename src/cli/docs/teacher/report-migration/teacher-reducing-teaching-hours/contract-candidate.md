# 教21-1 raw 匯入契約

使用者裁定見[決策紀錄](decision-record.md)，來源與正式唯讀事實見[盤點](gate1-source-assessment.md)，流程依[migration SOP](../../../shared-workbook-normalization/migration-sop.md)。Gate 1、Gate 2 已經主 agent 審閱放行；Gate 3 執行中。

## 範圍與權責

遷移單位是 11410 教21-1「專任教師減授授課時數情形－以系(所)統計」raw，資料期間為 113 下學期與 114 上學期。只匯入下列兩個**唯讀**原件：

- `11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx`，`教21-1`，第 8–4215 列的 4,208 筆，來源 `TVEDB`。
- `11410/資訊公開/教育部/第二次/2.xlsx`，`Sheet1`，第 2–7405 列的 7,404 筆，來源 `MOE`。其 113/2 馬偕醫學院原件代碼 `1085` 原樣保留。

技職平面檔、教育部第一次、第二次具名細粒度版、11210／11310 與校庫只作版本對照。教21-2 由同一 raw 表的校級 view 提供，無獨立匯入；兩個 view 的輸出驗收、正式寫入及發布均不在本輪。Gate 4 首次隔離 SQL 驗收發現正式 `varchar(150)` 對 6 個來源列改變系名字形；使用者已補充裁定所有來源系名字元碼點必須原樣保存。因此 raw 接受條件包括資料庫讀回系名在 `Trim()` 以外逐字完全一致；全新隔離庫以 `nvarchar(150)` 試驗此條件，舊 `varchar` 隔離庫保留。正式 schema 目前仍為 `varchar(150)`，正式 DDL/寫入不在本輪。

## 來源、標準平面表與目標

標準平面表固定 15 欄，依序為 `學年度, 學期, 學校代碼, 學校名稱, 學系代碼, 學系名稱, 聘書職級, 兼任行政職或執行專案計畫, 論文指導教授, 教學、研究、服務績效卓著者, 新進或擔任客、講座, 課程安排因素, 申請休假、進修或研究等, 借調或合聘教師, 其他`。技職原件的 `設立別, 學校類別` 與 `小計` 不寫 raw，但保留原列及來源欄位追溯；`小計` 須等於八原因之和，原件 4,208 列均相等。系所名稱只去頭尾空白，不改字形；學校名稱用於追溯，不拿來猜校鍵。

兩份 JSON mapping 方案須使用共用 Python，而非在 CLI 解析原格式：

| mapping | 來源表頭／資料範圍 | 欄位位置到 15 欄輸出 | 容許的結構轉換 |
| --- | --- | --- | --- |
| 技職原件 | `教21-1` 第 2–3 列雙層表頭；第 4–7 列為職級／期間提示；第 8–4215 列資料；尾列來源說明 | 來源 1,2,5,6,7,8,9,11–18 | 合併多層表頭、跳過明示提示列、`學校統計處代碼→學校代碼`、`系所代碼／名稱→學系代碼／名稱`、`教師聘書職級→聘書職級`；不動八原因值 |
| 教育部第二次 | `Sheet1` 第 1 列平面表頭；第 2–7405 列資料 | 來源 1–15 | 平面同欄複製及來源追溯；不聚合、不補值 |

每份 mapping 明列檔名 pattern、工作表、表頭、資料區、`stopBefore`、欄位、標準輸出表頭及允許轉換。共用 Python 產平面 Excel、轉換報告與 manifest，記錄原件 SHA、mapping SHA、產物 SHA、每個來源列號和欄位映射；報告的 `sourceDataRows` 保存每個來源資料列的完整有序儲存格，包括技職不輸出的設立別、學校類別與小計。manifest 的 `validationReportSha256` 綁定報告，`sourceDataChecksum` 綁定完整原列。CLI 只讀平面表、manifest、報告和 mapping，核對原列 checksum、列號、欄位投影與核定原件 SHA；不開啟原件 Excel，也不要求原件路徑在執行環境存在。JSON 預覽不得寫入資料庫。格式缺欄、錯序、來源 SHA 不符或追溯不完整即拒絕。

目標是 `dbo.sird_regular_teacher_reducing_teaching_hours`，正式唯讀 metadata 證實 14 欄全非空，`rpt_seq int IDENTITY` clustered PK，`hours decimal(10,2)`；唯一鍵依序 `(serial_number,period_key,data_source,university_key,isced_id,department_name,class,reasons)`，無 default/FK/check。正式 `department_name` 現為 `varchar(150)`，不足以原樣保存上述六列；隔離試驗採 `nvarchar(150)`，CLI SQL 目標須先驗 Unicode 欄位能力，避免靜默改字。每來源列八原因各產一 raw 列，含 0 值：技職預期 33,664、MOE 59,232 候選 raw 列，合計 92,896。`serial_number=1`，新增列 `active=N`、`trx_user=Robot`、`trx_user_serial_key=1`、交易時鐘產 `trx_date` 19 字元；`rpt_seq` 交由 SQL identity。期間與學校鍵由當次參照取得，不能硬編快照鍵；`data_source` 由 mapping 明定為 `TVEDB`／`MOE`，不以檔名推斷。

學期 `下/上→2/1`，只接受 113/2、114/1；以正式 `SYS_RPT_MST` 的有效唯一列查 `period_key`。學校代碼須在正式 `SYS_B_UNIVERSITY` 唯一查到 `ACTIVE=Y, IS_OLD=N` 現行鍵，查無或多鍵整批拒絕，保留完整原列。來源校名不作校鍵判定。來源 11,612 列系碼、系名、職級均非空；若未來輸入空系碼，舊程式會填 `N/A`，此例不在本次原件驗收範圍，該異常路徑不得被當作已核准的行為變更。系名與職級不可空。職級對應 `教授→Prof`、`副教授→Associate Prof`、`助理教授→Assistant Prof`、`講師→lecturer`，其他拒絕。系碼、系名及其他字串須符合正式欄位長度；目標不允許空值。

八原因各須為非負有限數字，原件空值、文字、超出 `DECIMAL(10,2)` 有效範圍或真正超過二位小數，整批拒絕，不補零。MOE 的 92 格浮點表示殘差（最大與最近二位小數差 `10^-14`）可在 CLI 轉為二位十進位；僅容許與最近二位小數差不逾 `10^-12` 的浮點表示殘差，記原始值及正規值供對帳。其他超精度值不得任意捨入或截斷。Python 不做業務數值轉換。技職 `小計` 與八原因不符時拒絕並記完整原列。

## 交易、重匯與既有行為差異

於同一交易查有效期間、唯一現行校鍵、同來源／期間／學校碼的既存現行及舊校鍵列。八原因組以正式唯一鍵（排除 `rpt_seq`）比對；既存同鍵同值完整八列則忽略，保留 `ACTIVE`、identity、校鍵及稽核欄；異值、缺任一原因、重複、兩種校鍵同組並存或舊鍵歧義均整批拒絕。完整同值的舊鍵組亦忽略，不以現行校鍵新增第二組。完全不存在的組用現行校鍵新增八列 `ACTIVE=N`。來源兩檔各自七欄鍵須唯一；跨來源可有相同學校／系所鍵，但 `data_source` 不同。任一 SQL 寫入失敗完整 rollback，既存內容及業務序號不變；修復後保留同庫既存資料重試。JSON 預覽零寫入。

既有舊匯入：來源每列固定八原因展列且零值也寫、`decimal.Parse` 遇空失敗、查不到學校即跳過、空系碼寫 `N/A`、講師寫 `Instructor`、檔名推斷來源、批次 BulkInsert 未見重匯保護。此次核准變更：查無學校整批拒絕；講師改小寫 `lecturer`；明定來源及精度；同值忽略、異值拒絕及舊鍵保護。舊 period service 查 `SYS_B_PERIOD`，本次需查正式 raw/view 使用的 `SYS_RPT_MST`，兩表鍵相容性不得假設。

## 七階段及驗收

1. `ReadSource`：共用 Python 唯讀核定 Excel，產平面表、報告及 manifest；CLI 讀這三份產物與 mapping，不讀原件 Excel。
2. `Validate`：CLI 驗標準 15 欄、原件核定 SHA、完整原列 checksum、來源列號與欄位投影，非標準格式拒絕。
3. `ApplyBusinessRules`：CLI 驗期間、學校、系所、職級、八值精度／小計與參照；所有失敗列保留原值。
4. `ShapeTarget`：每來源列產八原因 raw 列，保留來源列到八筆關係與原始／正規時數。
5. `PrepareWrite`：交易內重驗期間、校鍵和現行／舊鍵既存組，分類新增、同值忽略或整批拒絕。
6. `Commit`：只在隔離庫驗收交易寫入；任一失敗 rollback；正式庫維持 SELECT only。
7. `ProjectResult`：JSON 與拒絕清單記來源、原列號、原列完整有序儲存格、問題欄、原值、原因、衝突鍵／值、筆數與狀態。清單路徑先驗可寫；未能留存問題列就不能提交寫入。

Gate 2 須先建立可編譯 stub、Expected Graph 與契約 assertion，留下有效 Behavior RED build/discovery/TRX/原始 log，主 agent 審閱後才進實作。Gate 4 從原始 Excel 以獨立 oracle 逐來源列、逐八原因核對 Python 平面、CLI JSON、隔離 SQL；驗 4,208／7,404 列、八原因總和、92 格浮點殘差、零值、馬偕 `1085`、技職小計。失敗案例須含真超精度、空值、負值、來源重鍵、期間／校碼參照缺失與歧義、未知職級、系碼／名稱超長、同值現行與舊鍵保留、異值／缺原因／雙鍵拒絕、真 SQL 故障 rollback 及保留既存重試。正式庫 snapshot、隔離 SQL 結果與未驗 view 各自標示，不混作完成。
