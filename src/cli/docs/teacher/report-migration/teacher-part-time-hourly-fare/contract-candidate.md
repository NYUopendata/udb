# 教13 114 學年度匯入候選契約

狀態：**LOCKED**。114 兩司來源與業務規則已由使用者裁定，2026-10-12 主 agent Gate 1 審查通過。盤點事實見 [Gate 1 來源盤點](gate1-source-assessment.md)；共通前處理與驗收遵循 `../../../shared-workbook-normalization/migration-sop.md`。本契約限教13「私立學校兼任教師鐘點費－以校統計」；正式資料庫僅供唯讀參照，正式寫入與發布不在本批。

## 已核定範圍與來源

- 本批只處理 **114 學年度**技職司及高教司。112／113 年另案。
- 技職司核定原件：`11410/資訊公開/教育部/技職司/教13.技專私立學校兼任教師鐘點費.xlsx`，`工作表2`，表頭第 1 列，資料第 2–115 列，共 114 列，SHA-256 `d68c66ebd03d0de27dba562e218dec8abed46f553a8becdd869e8501c3928764`。
- 高教司核定原件：`11410/資訊公開/教育部/高教司/教13.高教-私立學校兼任教師鐘點費.xlsx`，`工作表1`，表頭第 1 列，資料第 2–85 列，共 84 列，SHA-256 `3e9e96a139740d2f269191326cbbf15b687b5c53f34894e6f0aad1c206fe215f`。
- 技職司回填檔、高教司 1205 公告、兩司校庫各批次僅供來源演變與獨立對照，不作本批輸入。不得合併其差異或改寫核定原件。來源根目錄為本機 `/home/cys/external/plan-work/匯入資料`，原件唯讀。
- 結構對應分別定義於 [TVEDB JSON mapping](normalization-tvedb.json) 及 [HEDB JSON mapping](normalization-hedb.json)。兩份輸出均保留 11 欄、原表頭順序與來源列號；結構前處理不得轉換旗標、日期或薪額值。兩份核定平面原件仍須經共用 Python 產出新平面產物、轉換報告與 manifest。
- CLI 只讀共用 Python 的平面產物及其 manifest／轉換報告，不重新解析原始 Excel。依來源 profile 驗證 manifest 的 `configId`、`sourceSheet`、`sourceSha256` 與上述核定原件 SHA；驗證 `configSha256` 等於本表冊對應 JSON mapping 的實際 SHA，`outputSha256` 等於實收平面產物 SHA，`validationReportSha256` 等於轉換報告 SHA，報告 `success=true` 且檢查全部通過。`sourceRowMapping` 必須完整涵蓋技職原件第 2–115 列或高教原件第 2–85 列、與平面資料逐列一對一，並與 `dataRowCount` 114／84 一致。任何來源、雜湊、列數或列號映射不符皆拒絕，不改讀原件或其他候選檔。

## 既有行為與已核定轉換

舊表單 `ImportExcel/OpenData/Teacher/FrmSirdPartTimeTeacherHourlyFare.cs` 寫入 `dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE`；第 1 張工作表、第 1 列表頭，逐來源列拆為教授、副教授、助理教授、講師四筆。新流程須先以每來源 JSON mapping 經共用 Python 產生約定平面 Excel、轉換報告與 manifest，再由 CLI 依來源追溯資訊讀取。平面原件仍須通過共用前處理，不能直送 CLI。

| 原件欄位 | 目標語意 | 核定／既有行為 |
| --- | --- | --- |
| 學年度、學期 | `PeriodKey` | 本批只接受 114；原件學期「上」保留作來源值，查 `SYS_RPT_MST` 的 114 上學期 ACTIVE 鍵；正式唯讀快照為 `00002090C5F2`，不得硬編此鍵 |
| 來源單位 | `DataSource` | 技職司 `TVEDB`，高教司 `HEDB`；應由來源 profile 明確指定，不以檔名包含字串猜測 |
| 學校代碼、學校名稱 | `UniversityKey` | 以校碼查 `SYS_B_UNIVERSITY` 現行校鍵，校名供來源核對；校鍵查不到或歧義應拒絕 |
| 授課時間 | `Timings` | 日間 `Day`、夜間 `Night` |
| 是否與公立大專校院一致 | `SameAsPublicUniversity` | 是 `Y`、否 `N`；技職平面 114 列皆為 `-`，須保留 `-`，不可推定為 Y、N 或空值 |
| 現行支給數額規定開始適用之日期 | `Date` | 依舊規則移除第一個括號起的說明，西元年份減 1911，月日字面位數保留；如 `2025-02-01` → `114/02/01`、`2025/8/1(已上傳相關規定檔案)` → `114/8/1`。來源日期格式不符、無效日期或轉換結果超過目標 `varchar(10)` 時指出來源列並整批拒絕，不保留未解析字串 |
| 教授、副教授、助理教授、講師 | `Rank`、`Salary` | 每來源列固定展開 `Prof.`、`A.P.`、`Asst.Prof.`、`lecturer` 四筆；薪額目標 `int`。任一薪額空白或非整數，報出原件來源列與欄位後整批拒絕，不以 0 代入 |

新列使用 `HAVE_DATA=Y`、`PartTimeTeacherHourlyFareSerialKey=1`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`、`ACTIVE=N`。既存同值忽略時保持原 `ACTIVE`（包括正式參照的 `Y`），不重新寫入。原件 198 列均無 `(校碼, 授課時間)` 來源重複，792 格薪額均是非零整數。正式 114 上學期既存 792 列全為 `ACTIVE=Y`；這是既存狀態，不代表新列需設為 Y。

## 核准變更與舊行為界線

舊表單在來源重複與既存同業務鍵上沒有整批查重政策，直接 bulk insert；本批改為來源重複整批拒絕、既存同值忽略與異值整批拒絕。舊表單對金額使用 `int.TryParse`，空白或非整數會寫 0；本批改為指出原件列與欄位後整批拒絕。舊表單依檔名字串推測 `DataSource`，本批由核定 profile 固定來源單位。舊程式的四職級展開、旗標與日期轉換、`ACTIVE=N` 則延續；不把正式庫既存 `ACTIVE=Y` 當成新增預設。

## 已核定鍵、重匯與錯誤處理

- 業務鍵為 `(PeriodKey, DataSource, UniversityKey, Timings, Rank)`。來源同業務鍵重複時，整批拒絕；不保留首列。
- 既存同業務鍵、`SameAsPublicUniversity`／`Date`／`Salary` 三欄同值則忽略；異值時整批拒絕。忽略既存列不得覆寫 `ACTIVE`、流水鍵或稽核欄。日期比較應以已核定轉換後的目標字串進行，不以不同來源格式的視覺日期推定相同。
- `dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE` 的 SQL 唯一鍵另包含 `PartTimeTeacherHourlyFareKey` 以及旗標，未直接強制上述業務鍵；CLI 須在寫入前完整檢查。批次寫入須在單一交易內，任何錯誤完整回滾，重試在既存資料保留的情況下驗證。新列 `ACTIVE=N`，同值忽略時既存列及其 `ACTIVE` 不變。
- JSON／預覽不得寫入資料庫；來源格式、年度、表頭、參照及目標欄位長度不符時拒絕，不猜測或改讀其他工作表。

## 七階段職責與驗收案例

1. `ReadSource`：接收共用 Python 產出的平面 Excel 及 manifest，保留來源列追溯。
2. `Validate`：核對 manifest／報告及來源、mapping、產物、報告四種雜湊、114／84 原列映射，並核對約定表頭、年度、學期、欄位型態與完整資料範圍；拒絕不符格式。
3. `ApplyBusinessRules`：查期間與學校參照，轉換授課時間、旗標、日期及職級；薪額空白或非整數時指出來源列並整批拒絕。
4. `ShapeTarget`：一來源列展開四職級目標列，建立可逐列核對的 JSON 預覽。
5. `PrepareWrite`：檢查來源與既存業務鍵，分類新增／同值忽略／異值拒絕，檢查目標長度；新列 `ACTIVE=N`，忽略時保持既存值。
6. `Commit`：以交易原子寫入新列，保留既存列；故障時回滾。
7. `ProjectResult`：回報來源、展開、入庫、忽略及拒絕筆數與逐列對應證據。

驗收須涵蓋：兩份原件 198 列 → 平面產物 → CLI JSON → 隔離 SQL 的 792 筆逐鍵逐欄對帳；來源／mapping／產物／報告雜湊及 198 列映射篡改的拒絕；日期原字面位數、日期格式錯誤／無效／超長拒絕、技職 `-` 旗標、高教 `Y/N`、四職級薪額；金額空白與非整數的來源列定位及整批零寫入；來源重複拒絕、既存同值忽略與異值整批拒絕；新列 `ACTIVE=N` 與既存 `ACTIVE=Y` 保持；部分補列、真實資料庫故障後完整回滾、既存不變與重試；JSON／預覽零寫入。預期值須直接從原件獨立建立，不能重用受驗 mapping 或轉換程式。

主 agent 已審查鎖定契約。Expected Graph、可編譯骨架與真實 Behavior RED 依 Gate 2 另留證據，不以本契約文字推定其已通過。
