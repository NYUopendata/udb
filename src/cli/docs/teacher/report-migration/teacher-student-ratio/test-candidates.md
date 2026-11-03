# 教5 raw 匯入測試基準

狀態：**契約已核定，案例待 Behavior RED 審查**。以下案例以 114 單表摘要與 [契約](contract-candidate.md)為依據，實際 RED／GREEN 須另留完整 log、TRX 與 source SHA。

| ID | 預期行為 |
| --- | --- |
| T5-01 | Python mapping 僅接受核定檔名、`工作表1`、精確八欄表頭；錯欄／改名／錯 sheet 拒絕。 |
| T5-02 | 147 列原值逐欄保留，原件第 2 列對應平面第 2 列與 manifest 原列號 2；來源／mapping／輸出雜湊一致。 |
| T5-03 | CLI 僅接受配對的平面 XLSX／manifest；錯來源 SHA、config ID、表頭、原列號、輸出 SHA 都在查參照前拒絕。 |
| T5-04 | `日間生師比` 取來源 20.775，AwayFromZero 得 20.78；不按人數重算；精度與 decimal(10,2) 範圍受驗。 |
| T5-05 | 年度不是 114、缺欄／缺值、非整數或負人數、無效比值、同檔重複校碼均整批拒絕並給原列號。 |
| T5-06 | 學校代碼必須對來源主檔唯一；無候選或多候選整批拒絕，不以 SBRD `CURRENT` 顯示狀態縮小候選。 |
| T5-07 | 每列固定 `DATA_SOURCE=STAT`、serial=1、HAVE_DATA=Y、ACTIVE=N、Robot；JSON 預覽與寫入計畫一致且不寫庫。 |
| T5-08 | 同一年度／學校／來源已有 raw 列時整批拒絕且既存不變；不同校或不同來源不誤拒。 |
| T5-09 | 寫入途中失敗完整 rollback，修正後可 retry；SEQ_RPT 在交易內，結果只計實際提交列。 |
| T5-10 | 正式 schema 已唯讀查得 14 欄、RPT_SEQ IDENTITY(1,1) 與 unique(YEAR,DATA_SOURCE,UNIVERSITY_KEY)；隔離 SQL 依 metadata 建立並逐欄比對，不宣稱正式庫寫入驗收。 |

原件驗收另用獨立讀取方式，逐來源列對平面產物、JSON 與隔離 SQL 的識別鍵、欄值、筆數、合計；114 彙編教5只作來源交叉對帳。
