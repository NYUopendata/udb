# 教14 Gate 1 來源與目標盤點

狀態：使用者已核定 114 平面原件與業務規則，2026-10-12 主 agent Gate 1 審查通過。盤點於 2026-10-12，worktree `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`、起點 `40b0a3d63`。原始 Excel 唯讀；正式 `HEIP_114_PRODUCTION` 僅執行 `SELECT`，零寫入。來源根目錄為 `/home/cys/external/plan-work/匯入資料`。

## 來源版本

`../inventory.json` 的教14 `report-2e2e2fa4b86979df` 有 112／113／114 共八個候選工作表，單一 profile `profile-e6fdf0b0a2a287ff` 仍記為 `CANDIDATE_NOT_APPROVED`，尚未更新清單狀態。112 有人事處整包與平面檔；113 有原平面檔、第二次修正平面檔、1206 整包及 1212 校庫整包；114 有下列兩個候選。使用者已核定本批限 114 平面檔，112／113 與 114 整包不入本批。

| 114 候選 | 工作表與範圍 | SHA-256 | 觀察 |
| --- | --- | --- | --- |
| `11410/資訊公開/教育部/人事室/教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx` | `工作表1`，101×9，第 1 列表頭、第 2–101 列為 100 校 | `bc5b6389e6fdc025fc1ae8ad8b37d70a80593b6a71d1e305ad94f1a7319903bb` | 平面，第 8 欄為「再任專任職技人員人數」 |
| `11410/資訊公開/教育部/人事室/1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx` | `教14`，113×9，第 1–3 列為標題／表頭、第 4–103 列為 100 校、第 104–113 列為統計說明 | `202417b6e6dde8fedc0d45e6697d5d8685e8d11a413c7d77ab00e91fc8914eef` | 第 8 欄為「再任專任職員人數」，說明明定為「專任編制內職員」 |

兩個 114 候選以學校代碼比對，校碼集合相同且無同校重列；100 校的 9 個資料值共 900 格逐格相同，差異為表頭與統計說明。兩份來源的四個計數欄均無空值或非整數；小計合計 504，分項合計教師 427、第二類 76、研究 1；各校小計均等於三分項合計。存在值為零的校列，不能用「非零」判斷是否匯入。公告文字的「職員」與平面及舊匯入的「職技人員」不能直接視為同義；本批已核定依平面「職技人員」與舊目標 `vocational`，公告只作版本對照。可重現的唯讀查核見 [腳本](oracle/gate1_readonly.py)與[摘要](gate1-readonly-summary.json)。

113 原平面與第二次修正平面的同一校值已有差異，例如校碼 1001 小計 4→5、職技 1→2；跨年版本不可混作 114 來源。112／113 的來源評選另行核定。

## 舊程式及正式庫

實際舊路徑：`ImportExcel/AgentMain.cs` 的 `WorkingAfterRetirement` 操作 → `ReportProcessing/Processors/WorkingAfterRetirementProcessor.cs` → `OpenData/Teacher/FrmWorkingAfterRetirement.cs` → `OpenDataInputModel/Teacher/SirdWorkingAfterRetirement/{Command,Entity}`。舊命令只取學年度、校碼及三分項；忽略設立別、學校類別、校名及小計。每校展開三筆：`regular`、`vocational`、`research`，`serial_number=1`、新列 `ACTIVE=N`。舊 `Count.FromString` 以 `int.TryParse` 解析，錯值會落為 0；`Count.Validate()` 雖有驗證規則，但本路徑未見呼叫。來源由檔名推測，不能據此核定新 CLI 來源。舊程式沒有同值重匯或來源重列的明確處理。

2026-10-12 對正式 `HEIP_114_PRODUCTION` 執行 `sys.columns`、`sys.indexes`、`sys.default_constraints`、`sys.foreign_keys` 及資料唯讀查詢：`dbo.SIRD_WORKING_AFTER_RETIREMENT` 有 11 個 NOT NULL 欄；`rpt_seq int identity` 為主鍵，另一唯一鍵為 `(serial_number, year, data_source, university_key, position)`。`year`、`serial_number`、`count` 為 `int`，來源及校鍵為 `varchar(12)`、職位為 `varchar(20)`、`active varchar(1)`、`trx_user varchar(12)`、`trx_user_serial_key int`；無 default 或 FK。正式 114 資料為 `MOE` 100 校×3＝300 筆，`serial_number=1`、`ACTIVE=Y`，無業務鍵重列；三職位合計與來源相同，透過 `SYS_B_UNIVERSITY` 校鍵對映後 300 筆逐值零差、無缺校或多校。正式校鍵均為現行 `ACTIVE=Y`／`IS_OLD=N`，校碼 1002 的 `UNIVERSITY_SERIAL_KEY=2`，不可預設 serial 1。正式資料僅供唯讀對照，不是此次匯入執行結果。

舊程式的 DataTable 欄名為 `TRX_USER_KEY`，正式 SQL 目標欄名實際是 `trx_user`；舊 `SqlBulkCopy` 未設定欄名 mapping，且將例外捕捉後不往上拋。新 CLI 須依正式 schema 明確寫 `trx_user`，不能照抄 DataTable 欄名或據舊函式表面成功推定資料成功。

## 已核定規則

使用者核定：本批僅 114；獨立平面檔為原件，第 8 欄「職技人員」沿用 `vocational`；逐校驗算小計，空白／非整數／負數或小計不符時指出原列並整批拒絕；`data_source=MOE`，業務鍵為 `(serial_number=1, year, data_source, university_key, position)`，來源重列或既存異值整批拒絕、同值忽略且既存 `ACTIVE` 不變、新列 `ACTIVE=N`。完整規則見[契約](contract-candidate.md)。本盤點仍不是前處理、RED 或匯入驗收結果。
