# 教5 日間學制生師比 raw 匯入契約

狀態：**使用者已核定業務範圍；來源 5 案及寫入 7 案有效 Behavior RED 經主 agent 審查；正式 schema metadata 唯讀查證完成；隔離驗收經主 agent 複核通過**。本契約只授權 114 原件的隔離實作與驗收，不宣稱正式庫寫入驗收。共通關卡依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)，來源唯讀盤點見 [source-inventory.md](source-inventory.md)。

## 範圍與權威

- 唯一匯入來源：`local-imports/11410/資訊公開/教育部/統計處/教職類/教5.日間學制生師比-以「校」統計.xlsx`，工作表 `工作表1`，SHA-256 `2baadbb424016e39a1252107f9aebfd4814dd2a0f3df72d9b5a56aacdc6fce16`，第 1 列為八欄表頭，第 2–148 列為 147 校。第 1 欄年度必須為 114。
- `TO平台PART1_114學年公開指標資料_(教師類).xlsx` 的 `教5` 僅作獨立來源對帳，不再次匯入。112、113 年度另案。
- 目標 raw 表 `dbo.STAT_UNIVERSITY_TEACHER_STUDENT_RATIO`；既有衍生 `OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW` 的學生數／比值重算、發布與驗收另案。raw 匯入不依 view 結果改寫來源值。
- [正式 schema metadata 唯讀查證](formal-schema-readonly-check.json)確認 14 欄、`RATIO decimal(10,2)`、`RPT_SEQ int NOT NULL IDENTITY(1,1)`、PK(`RPT_SEQ`)，以及 unique(`YEAR`,`DATA_SOURCE`,`UNIVERSITY_KEY`)。既有[靜態 ERD](../../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_TEACHER_STUDENT_RATIO.md)未記 identity 與 unique；隔離表必須依正式 metadata 補足，不得只照舊 ERD 建置。

## 前處理與資料模型

- [normalization.json](normalization.json) 是單表摘要的唯一 mapping：精確工作表、單層八欄表頭、原欄順序與原值，輸出同順序的平面 XLSX；共用 Python 產出來源列號、欄位對應、隔離列原值、來源／mapping／產物雜湊、轉換報告與 manifest。原件唯讀，不用彙編格式猜表頭或回退。
- CLI 只讀配對的平面 XLSX／manifest，先驗核定來源 SHA、mapping SHA、工作表、表頭、原列追溯及產物雜湊；任何不符整批拒絕，JSON 預覽不寫庫。正規化不計算生師比、不改數字、校名或校碼。
- 每筆 raw 輸入映射：`學年度→YEAR`；`學校代碼→UNIVERSITY_KEY`（依來源學校主檔唯一查得）；`日間學生數→STUDENT_COUNT`；`日間專任教師(含助教)→TEACHER_COUNT`；`日間生師比→RATIO`。`設立別`、`學校類別`、`學校名稱`為來源對帳欄，不寫 raw 表。比值**取原件數字**並依 legacy `AwayFromZero` 四捨五入至 2 位，不能以學生數÷教師數重算。
- 每列 `TEACHER_STUDENT_RATIO_SERIAL_KEY=1`、`DATA_SOURCE=STAT`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`。`TRX_DATE` 在提交時依現行共用格式取得；`TEACHER_STUDENT_RATIO_KEY` 依同交易 `SEQ_RPT` 配號。`RPT_SEQ` 由正式表 identity 配號，bulk 寫入不帶該欄、不啟用 `KeepIdentity`。

## 驗證、交易與錯誤處理

- 精確八欄、每列完整、年度 114、學校代碼非空且同檔唯一、數量為非負整數、比值為有限非負十進位且可存入 `decimal(10,2)`。格式錯誤、缺值、未知或多候選學校代碼、來源重複校碼均整批拒絕，附來源列號及原因；不得沿用 legacy 空白 catch 或跳列。來源比值與計算比值若不同，保留原件值並在驗收記差異；不自動修正或隔離該列。
- 依來源學校主檔唯一識別學校，不能以 SBRD `CURRENT` 顯示狀態篩除來源主檔身分；沿用共用 lookup 的缺校及多候選拒絕規則。參照資料查詢在預覽可讀，但不寫庫。
- **重匯政策**：同一 `YEAR=114`、`UNIVERSITY_KEY`、`DATA_SOURCE=STAT` 已有 raw 列，或批次內重複此鍵，整批拒絕，不更新、不忽略、不留下部分寫入。完整驗收須保留既存資料重跑，證實失敗 rollback、既存資料不變及修正後 retry；不能清庫後當作重匯通過。正式 unique constraint 是資料庫最後防線，應用層仍須給可理解的整批拒絕結果。
- 7 階段：`ReadSource` 驗 manifest／原件雜湊；`Validate` 驗平面表結構與列；`ApplyBusinessRules` 解析年度／數值與比值精度；`ShapeTarget` 投影 raw 欄；`PrepareWrite` 查唯一學校鍵並組預覽計畫；`Commit` 同交易檢查重匯、配 `SEQ_RPT` key、寫入；`ProjectResult` 回傳來源／實際提交筆數與錯誤。只 `Commit` 可寫入。

驗收從唯讀原件獨立建立 147 列逐欄預期，先對平面產物及 manifest，再對 CLI JSON 與隔離 SQL；核對已驗正式 schema、原始校碼→來源主檔 key、筆數／合計及每個欄位。正式 schema／參照快照、隔離環境與正式資料操作須分開標示；正式庫寫入不在本次授權。
