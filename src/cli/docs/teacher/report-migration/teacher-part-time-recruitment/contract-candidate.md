# 教15 raw 匯入契約候選

狀態：**LOCKED，2026-10-12 主 agent Gate 1 放行**。本文件記錄教15核定規則；來源與正式庫觀察依[Gate 1 盤點](gate1-source-assessment.md)，使用者裁定依[決策紀錄](decision-record.md)。

## 範圍與資料語意

本批已核定為 114 學年度、人事室獨立平面檔 `教15.兼任教師聘任情形.xlsx` 的 `工作表1`，第 2–148 列，SHA-256 `494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c`。112／113、1141208 整包公告、衍生 view、正式匯入及發布均不在本批。公告只對照 147 校六欄、四組小計與統計說明。

目標為 `dbo.sird_part_time_teacher_recruitment`，正式 12 欄均 NOT NULL，`rpt_seq int identity` 為 PK，唯一鍵 `(serial_number,year,data_source,university_key,situation,major_job)`，無 default、FK。一校六欄逐一展開為六筆：不予再聘→`fired`、再聘→`rehired`、新聘→`new`；「具本職」→`major_job=Y`，「未具本職」→`N`。保留原始整數值，包含零；不由小計重算明細，也不把公告獨有小計寫成額外 raw 列。來源的設立別、學校類別、校名只作追溯及參照檢查，目標表不存這些欄。`year=114`、`serial_number=1`、`data_source=MOE`、新列 `ACTIVE=N`、`trx_user=Robot`、`trx_user_serial_key=1`；`trx_date varchar(19)` 由 CLI 交易時鐘提供，`rpt_seq` 由資料庫 identity 配發。正式 schema 的 `trx_user` 不沿用舊 DataTable 的 `TRX_USER_KEY` 名稱。

所有來源校碼須解析到唯一 `ACTIVE=Y, IS_OLD=N` 現行參照；`0007` 使用現行鍵 `00001820B2E6`。正式 114 教15已有該校舊鍵 `0000000A4983` 六筆；CLI 寫入準備階段在同一交易內偵測同校碼、同年度、同來源任何舊鍵既存列，整批拒絕並匯出含舊鍵、現行鍵、既存筆數的衝突清單，不自動更正、複製、失活或另增現行鍵列。JSON 預覽不查既存衝突，標示 `existingConflictCheck=not_run`、`committable=false`、`written=0`，不可將目標列稱為 ready。正式更正另案。

## 格式與七階段責任

1. 原始 Excel 唯讀保存，核對 SHA、工作表、147 列及六欄表頭。
2. 逐來源建立 JSON mapping，指定 `工作表1`、第 1 列表頭、第 2–148 列、11 個輸出欄與來源列追溯；只做明定格式處理。
3. 共用 Python 依 mapping 產平面 Excel、轉換報告與 manifest；不替代業務驗證。
4. CLI 僅接收約定平面檔及來源追溯資訊，拒絕錯表頭、錯 SHA、錯工作表或範圍。
5. CLI 驗證年度、六欄為非負 SQL `int`、來源重列，取得校碼對應的現行參照鍵，展開六筆，建構業務鍵。空白、非整數、負數、溢位、參照錯誤須收集全部問題，指出來源原列、校碼、欄名、原值、原因，整批拒絕。
6. CLI JSON 預覽不寫資料庫；交易寫入前檢查同校碼舊鍵衝突、來源與既存鍵，既存同鍵同值忽略且全部既存欄保持、異值整批拒絕；錯誤時完整回滾，新增列 `ACTIVE=N`。
7. 獨立由原件建立 147×6 預期值，逐列逐欄比較 Python 平面、CLI JSON、隔離 SQL；正式 schema／參照 SELECT 快照與隔離寫入分開標示；驗證保留資料重匯、異值拒絕、真 SQL 故障 rollback 與 retry。

## 建議驗收案例

核對來源 147 校×11 欄、公告 882 明細格、目標 882 列及六組欄位總和；校碼 0007 的新／舊鍵及舊鍵衝突拒絕單獨核對。來源 duplicate、空白、非整數、負數、溢位及錯年度均整批拒絕且匯出原列／校碼／欄名／原值／原因 CSV；零為合法值。CSV 為本機 UTF-8，固定欄位 `source_row,university_id,column_name,raw_value,reason`，一個問題一列、按來源列／欄位／原因穩定排序。CLI 的匯入及預覽須指定 `--error-output`；清單不可寫時亦拒絕。逐校原值及問題 CSV 留本機忽略位置，git 僅記摘要。全量重匯同值忽略、部分補列、既存異值整批拒絕、實際 SQL 故障回滾後重試，並逐案驗證既存 `ACTIVE`、identity 和交易結果。

## 舊行為與建議變更

舊路徑遇錯數值會以 `int.TryParse` 落為 0，沒有明確重匯防護；核定新規則改採整批嚴格拒絕、問題清單與同值冪等。舊程式 `Find(id,false)` 對 `0007` 雙鍵無穩定選擇，正式資料使用舊鍵；新 CLI 依核定改用現行鍵並拒絕舊鍵衝突。正式資料只作 SELECT 對照，隔離庫演練不能視為正式更正或匯入。
