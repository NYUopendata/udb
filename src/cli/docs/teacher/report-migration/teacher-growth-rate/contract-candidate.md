# 教6 近3學年度專任教師數增減比率 raw 匯入契約草案

狀態：**Gate 1 LOCKED（主 agent 已審查）；來源、原件值、比率採值與重匯政策已核定**。Gate 2 前處理、有效 Behavior RED、Expected Graph、CLI 與驗收另依實際證據逐關記錄。共通流程依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)，來源與正式 schema 唯讀事實見 [source-assessment.md](source-assessment.md)。

## 已核定範圍與政策

- 本次唯一匯入原件為 `local-imports/11410/資訊公開/教育部/統計處/教職類/教6.近3學年度專任教師數增減比率-以「校」統計.xlsx` 的 `工作表2`，SHA-256 `35f8b69c6637a3ee81a9bf113d7db1109e740777bcf92ee0d731085e4049c6fa`。第 1 列是 12 欄表頭，第 2–148 列為 147 校、年度均為 114。114 彙編 `教6` 只作獨立來源對帳；112、113 另案。
- **核准新增重匯政策**：同一 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, REGULAR)` 已有 raw 列，或本批來源重複此鍵，整批拒絕並回滾；不更新、不忽略、不留部分寫入。須在保留既存資料的隔離庫驗證重匯、失敗 rollback、既存資料不變及修正後 retry。正式 unique index 含 `TEACHER_GROWTH_RATE_KEY`，不會單獨執行此政策；此政策不宣稱為舊 WinForms 行為。
- `1R10` 在核定單表的前兩個較舊年度人數及相應兩個比率欄均為數值 `0`，本批按該原件值 `0` 處理。彙編的空白／`-` 僅作來源表示差異紀錄，不用來覆蓋已核定單表。
- 三個增減率直接採核定單表的**百分比數值**寫入目標 `decimal(10,4)`，例如原件 `-0.28` 寫 `-0.2800`，不除以 100，也不依人數重算。單表原值已固定至兩位，舊匯入的向下取四位對本來源不改變數值；不得用彙編較精確的公式快取值取代原件。
- 原件 OOXML 某些數值格含浮點表示尾數（例如 `-0.28000000000000003`）；前處理逐格保留底層文字，CLI 投影至 `decimal(10,4)` 時取得核定單表的兩位百分比值。核對見 [前處理證據](preprocessing-evidence.md)，不得以顯示文字差異誤判為 Python 改值。

## 目標與既有行為候選

- 既有 [WinForms 匯入](../../../../../../ImportExcel/OpenData/Teacher/FrmStatRegularTeacherGrowthRate.cs)寫 `dbo.STAT_REGULAR_TEACHER_GROWTH_RATE`；本批提議只遷移此 raw 匯入。既有 `OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW` 的衍生顯示、啟用與發布不由 raw 匯入結果推定完成。
- 原件 `學年度→YEAR`；`專任教師數114／113／112／111學年度` 依序對 `CURRENT/NEARLY_1/NEARLY_2/NEARLY_3_TEACHER_COUNT`；`專任教師增減比率114／113／112學年度` 依序對 `CURRENT/NEARLY_1/NEARLY_2_GROWTH_RATE`。`學校代碼` 經來源學校主檔唯一查得 `UNIVERSITY_KEY`。`設立別`、`學校類別`、`學校名稱`僅作來源追溯，不覆蓋主檔。
- 舊匯入的非來源欄為 `TEACHER_GROWTH_RATE_SERIAL_KEY=1`、`DATA_SOURCE=STAT`、`REGULAR=Full`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`；`TRX_DATE` 取系統交易時間，`TEACHER_GROWTH_RATE_KEY` 由 `SEQ_RPT` 配號。正式 `RPT_SEQ` 是 identity，不能把舊 DataTable 的自增值當成正式配號規則。本批沿用上述固定值與配號規則。

## 前處理、驗證與責任邊界

- JSON mapping 須精確指定 `工作表2`、第 1 列 12 欄單層表頭、欄序及第 2–148 列；共用 Python 產生保留原值與同序表頭的平面 XLSX、原列號／欄位對應／雜湊 manifest 及轉換報告。單表已平面化，仍須真正經共用前處理核對並產出，不可只複製檔案。Python 不計算比率、不補值、不決定學校鍵。
- CLI 只接收該平面 XLSX 與配對 manifest，核對來源與 mapping 雜湊、來源列追溯及表頭。年度須為 114，校碼非空且在本批互異，四個人數須為非負整數，三個比率須為有限且可存入 `decimal(10,4)` 的原件百分比數值。來源缺值、型別／欄數錯誤、未知或多候選校碼，整批拒絕並給原列號與原因；不跳列、不以 0 補新缺值。核定單表的 `1R10` 數值 0 是有效原值。
- `UNIVERSITY_KEY` 用來源學校 master 身分查詢，保留四字元校碼、`ACTIVE=Y`、`IS_OLD` 非 Y、`DISTINCT` key/name 及唯一候選拒絕；不以 SBRD `CURRENT` 顯示狀態篩掉來源身分。JSON 預覽與驗證可唯讀查參照，不得寫庫。
- 七階段職責：`ReadSource` 驗來源／manifest；`Validate` 驗 12 欄結構與原列；`ApplyBusinessRules` 驗數值、百分比原值及年度；`ShapeTarget` 投影 raw 欄與固定值；`PrepareWrite` 查唯一學校鍵並準備預覽；`Commit` 在同一交易檢查重匯、配 `SEQ_RPT` key、寫入並由資料庫配置 identity；`ProjectResult` 回傳來源列、提交筆數及錯誤。僅 `Commit` 可寫入。

## 驗收案例與剩餘關卡

- 來源結構：核定 SHA、精確工作表及 12 欄表頭通過；錯工作表、改表頭、改列數、改來源雜湊拒絕。平面產物、轉換報告及 manifest 保留原列號及原值，`1R10` 的四個 0 不被改寫。
- 數值：正、負及零比率皆直接採原件百分比；不除以 100、不依人數重算、不從彙編公式補精度。人數負值、小數、比率非數字／超範圍及缺值逐案拒絕。
- 參照與寫入：147 校碼逐一唯一映至來源 master；缺校、多候選、同檔重複校碼整批拒絕。JSON 預覽無 DB 寫入；隔離 SQL 147 列逐欄、鍵、identity、比率精度、筆數與合計與原件獨立 oracle 一致。
- 交易：保留既存資料重匯，同年度／來源／學校／專任類別重複時整批拒絕；故障注入證實完整 rollback、既存資料不變，修正後 retry 成功。正式 schema／參照快照、隔離驗收與正式庫寫入分開記錄。

Gate 2 的 JSON mapping、可編譯骨架、測試、[Expected Graph](expected-graph.md)與[Behavior RED](red-evidence.json)已經主 agent 審查，隨後完成實作與[隔離驗收](acceptance-record.json)。資料驗收獨立由唯讀原件建立預期值，逐來源列及逐欄核對平面產物、CLI JSON 與隔離 SQL。正式庫寫入、發布及衍生 view 驗收不在本批完成宣稱內。
