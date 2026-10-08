# 教6 來源唯讀盤點

狀態：114 學年度單表來源、比率採值、`1R10` 原值及重匯政策已核定；採核定單表原值，整包僅對照。本紀錄為原件與正式 schema／來源學校主檔的唯讀觀察，不是 normalization、CLI 或資料驗收。共通關卡見 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)。

## 已核定來源

- 來源根目錄：`/home/cys/external/plan-work/匯入資料`；相對路徑：`11410/資訊公開/教育部/統計處/教職類/教6.近3學年度專任教師數增減比率-以「校」統計.xlsx`。
- 工作表：`工作表2`；原檔 SHA-256：`35f8b69c6637a3ee81a9bf113d7db1109e740777bcf92ee0d731085e4049c6fa`。148 列、12 欄；第 1 列為表頭，第 2–148 列為 147 筆資料。
- `TO平台PART1_114學年公開指標資料_(教師類).xlsx` 的 `教6` 僅用於獨立來源對帳；112、113 年候選原件不在本次匯入範圍。

| 欄序 | 原件表頭 | 147 筆觀察 |
| ---: | --- | --- |
| 1 | 學年度 | 整數 114，無缺值 |
| 2 | 設立別 | 文字，無缺值 |
| 3 | 學校類別 | 文字，無缺值 |
| 4 | 學校代碼 | 147 個互異四字元代碼，含 8 個 `1R..` 英數碼 |
| 5 | 學校名稱 | 文字，無缺值 |
| 6 | 專任教師數114學年度 | 非負整數，無缺值 |
| 7 | 專任教師數113學年度 | 非負整數，無缺值 |
| 8 | 專任教師數112學年度 | 非負整數；`1R10` 為 0 |
| 9 | 專任教師數111學年度 | 非負整數；`1R10` 為 0 |
| 10 | 專任教師增減比率114學年度 | 數值，無缺值；負數 104 筆、零值 7 筆 |
| 11 | 專任教師增減比率113學年度 | 數值，無缺值；負數 99 筆、零值 11 筆 |
| 12 | 專任教師增減比率112學年度 | 數值，無缺值；負數 96 筆、零值 9 筆 |

原件 12 欄均無空值、前後空白或 Excel 錯誤值。以目前共用 `shared.university_lookup/3.0.0` 的來源 master 規則，唯讀查詢正式 `HEIP_114_PRODUCTION.dbo.SYS_B_UNIVERSITY`，147 個校碼皆有唯一候選；缺校 0、多候選 0。這是查詢當下的參照觀察，隔離驗收仍須鎖參照快照。

## 114 兩份來源的表示差異

彙編 `TO平台PART1_114學年公開指標資料_(教師類).xlsx`／`教6` 的 SHA-256 為 `9884ff07191c83ed02b20d53ca552d669baac455bb81f0edccecdf66cd1f0507`。它有四列表頭及 147 筆資料；依學校代碼與單表 147/147 配對。設立別、學校類別、校名與四年人數除 `1R10` 外逐欄相同。彙編三個比率欄是公式快取的較精確數值，單表為其四捨五入至兩位的固定數值；逐欄原值差異分別為 133、128、131 筆，數值可比列的兩位四捨五入結果均相同。`1R10` 在彙編的前兩個較舊年度人數為空白、相應兩個比率為 `-`；單表這四格均為 0。本批採核定單表原值，整包僅對照，不作值轉換。

## 正式 schema 唯讀核對

以既有 `ImportExcel/App.config` 的正式連線設定在記憶體中連接 `HEIP_114_PRODUCTION`，只查 `OBJECT_ID`、`sys.columns`、`sys.types`、`sys.default_constraints`、`sys.indexes`、`sys.index_columns`、`sys.foreign_keys`、`sys.check_constraints`、`sys.triggers`；未查業務表資料、未寫入，亦未記錄連線密碼。

目標候選 `dbo.STAT_REGULAR_TEACHER_GROWTH_RATE` 有 19 欄且全部 `NOT NULL`；`RPT_SEQ int IDENTITY(1,1)` 為 clustered PK。三個比率欄為 `decimal(10,4)`。另有 nonclustered unique index `UK_STAT_REGULAR_TEACHER_GROWTH_RATE`，鍵序為 `(TEACHER_GROWTH_RATE_KEY, YEAR, DATA_SOURCE, UNIVERSITY_KEY, REGULAR)`；因含新配發的 key，不能單靠此索引拒絕同年度／來源／學校／專任類別重匯。未發現 default、FK、check 或 trigger。[靜態 ERD](../../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_REGULAR_TEACHER_GROWTH_RATE.md)漏列 identity 與 unique，隔離驗收須依正式 metadata 建置。

既有 WinForms [匯入程式](../../../../../../ImportExcel/OpenData/Teacher/FrmStatRegularTeacherGrowthRate.cs)以年度組動態欄名、`DataFormatter` 讀值，將比率向下取至四位小數，寫入上述 raw 表；它不是 114 彙編多列表頭的解析器。既有 [報表 view](../../../../../../Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW.md)另以 `decimal(5,2)` 顯示比率並篩最大啟用／未啟用年度，不能替代 raw 原值驗收。
