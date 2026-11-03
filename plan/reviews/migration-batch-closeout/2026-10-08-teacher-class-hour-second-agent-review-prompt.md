# 教4-1 migration 第二個 agent review

請以 code review 角度檢查 114 年技專與高教第三次教4-1逐人匯入的完整 SOP 驗收。只讀審查，不修改檔案或資料庫。先列 findings 並依嚴重度排序，引用路徑與行號；若無 findings，明列剩餘風險。

## 批次與範圍

- 既有匯入實作：`d7ff6400e`；歷史 SOP 缺口揭露：`16b3baf1d`。
- 本輪尚未提交的 COE、當前契約／Expected lock、fresh Observed、獨立原件 oracle、隔離庫首匯／重匯／失敗回滾／重試證據，都在 `src/cli/docs/teacher/report-migration/teacher-class-hour/`。
- 舊程式：`ImportExcel/OpenData/Teacher/FrmSirdTeacherStatistics.cs`。
- 新程式：`src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherClassHour*.cs`、`CommandLine/TeacherClassHourCommand.cs`、`Infrastructure/Persistence/*TeacherClassHour*.cs`、`Queries/DapperTeacherClassHourReportMasterQuery.cs`、共用 Python normalization 的本批差異。
- 契約與清單：`src/cli/docs/teacher/report-migration/teacher-class-hour/`、`src/cli/docs/teacher/report-migration/teacher-migration-checklist.md`、`src/cli/docs/shared-workbook-normalization/migration-sop.md`。

## 既有驗證與刻意差異

- 先前 CLI UnitTests 1,340 passed；Python 285 passed／28 subtests。正式 schema 唯讀 metadata 確認 45 欄與 `RPT_SEQ IDENTITY(1,1)`，無 PK／unique／索引。
- 本輪獨立 oracle 直接從原 XLSX/openpyxl 與原 BIFF XLS/xlrd 讀取：兩來源共 81,682 列、1,684,893 原件格逐格對平面 0 差異；CLI JSON 對直接原件重建目標值，隔離 SQL 42 靜態欄位共 3,430,644 格 0 差異。首匯、留存資料重匯拒絕、注入 SQL 失敗完整回滾與不清庫重試已執行；請自行核對證據與數字。
- 舊 WinForms 依精確舊表頭且以 `TransactionScopeOption.Suppress` bulk；新 CLI 明示 114 表頭別名、使用單一交易、同年度／學期／來源批次已存在時拒絕。新 CLI 不輸入 `RPT_SEQ`，由資料庫 identity 產生。高教來源沒有教師 ID，11 組同值列按原列號各保留一筆。
- 不對正式庫寫入；正式資料僅唯讀 metadata，隔離庫參照值來自已驗快照但 `SELECT INTO` 未保留參照索引。報表 view 五職級平均不屬本批。
- 歷史 Expected 事前鎖定、各批 RED fill 前獨立簽核無證據，保留 `historical_sequence_gap`。本輪 prospective gate 不追認過去。

## Review 要點

1. 核對 SOP 各 gate 的事實與限制，尤其獨立 oracle 是否重用受驗程式／mapping、動態欄位與交易證據是否充分。
2. 對照舊程式與核定契約，看 45 欄轉換、來源主檔查詢、參照查詢、批次重複、序號、`ACTIVE=N` 是否有未核准差異。
3. 檢查共用 normalization 變更對既有表冊的回歸風險，及七階段 runtime 是否真走 tracked pipeline。
4. 審查隔離庫與正式 schema／參照快照的差異、正式庫未寫入的證據邊界、進度清單與 commit 範圍。
5. 指出任何需要補測、改碼或降級驗收狀態的問題；勿把 build/unit、隔離環境或歷史缺口誤報成正式資料驗收完成。
