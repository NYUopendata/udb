# 教7 來源唯讀盤點

狀態：使用者核定以 `11410` 交付批次的技專與高教**第三次單表**作本批來源；兩檔內容均為 **113 學年度**。本文只記來源與正式資料庫唯讀事實，不代表契約、前處理、匯入或驗收已完成。共通關卡見 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)。

## 核定來源與版本差異

來源根目錄：`/home/cys/external/plan-work/匯入資料`。以下路徑均相對於此目錄；兩檔資料工作表皆為 `工作表1`，第 1 列為表頭。

| 單位 | 相對路徑 | SHA-256 | 資料列／學校 |
| --- | --- | --- | ---: |
| 技專校庫 | `11410/資訊公開/技專/第三次/教職類/113技專教7.專任教師升等通過人數及其通過比率.xlsx` | `50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152` | 167／65 |
| 高教校庫 | `11410/資訊公開/高教/第三次/教職類/113-高教教7.專任教師升等通過人數及其通過比率.xlsx` | `06ec22601ee05bb23f21f111c130c2f79009d5a235c1bff1170ea1be9720b63a` | 145／69 |

同批第一次與第二次僅作修訂對照。第三次相對第一次：技專第 143 列，學校代碼 `1078`、`專門著作(學術)` 的申請數 `5→6`、教授數 `1→2`；高教第 6 列 `0004` 的申請數 `35→36`、教授數 `23→22`，第 100 列 `1016` 的申請數 `25→23`、教授／副教授數 `7→6`／`10→9`。第二次與第三次將資料格轉成文字比較後相同；檔案及工作表名稱不同，技專第一次另附 52×4 的 `工作表2`。盤點清單 `observed_candidates` 對第三次兩檔的 flags 均為空；`profile_evidence` 只記第二次候選，且其 `original_flags: 不用匯` 與 `observed_candidates` 的空 flags 不一致，不能用第二次 profile 取代本次核定來源。

## 原件結構與數值

兩檔表頭相同，依序為：`學年度`、`學校代碼`、`學校名稱`、`是否為教育部全部授權自審學校`、`升等方式`、`申請升等人數`、`升等教授人數`、`升等副教授人數`、`升等助理教授人數`。學年度皆為字串 `113`；技專四個人數欄為非負整數**文字**，高教為 Excel 整數。九欄均無空值，四個人數欄無非數字符號。授權欄僅 `是`／`否`；升等方式有七種，與既有 importer 映射一致，但高教 `專門著作(教學實踐研究) ` 的 14 列含尾端空白，既有 importer 會 `Trim()`。

| 單位 | 申請／教授／副教授／助理教授合計 | 四欄零值列數 |
| --- | --- | --- |
| 技專 | 513／119／194／80 | 0／126／69／119 |
| 高教 | 1,439／506／631／80 | 0／63／48／115 |

兩來源學校代碼不交叉；同校升等方式無重複，同校授權值一致，逐列三種通過數合計不超過申請數。未見未知升等方式。既有 WinForms [匯入程式](../../../../../../ImportExcel/OpenData/Teacher/FrmSirdRegularTeacherPromotionStatistics.cs)依檔名把技專／高教分別標成 `TVEDB`／`HEDB`，每來源列展成四筆 raw：申請數為 `PROMOTION_STATUS=A, RANK=-`，三個通過數為 `PROMOTION_STATUS=B` 且職級依序 `Prof.`、`A.P.`、`Asst.Prof.`；零值列亦寫入。核定範圍合計應有 312 來源列、1,248 raw 列。raw 表不含來源列號，前處理報告／manifest 與 CLI JSON 須保留來源檔、工作表、原列號及四筆展開關係，供逐列對帳。

## 正式 schema 與來源學校主檔唯讀查證

以現有 `ImportExcel/App.config` 的 `HEIP_Conn` 連線設定，只查正式 `HEIP_114_PRODUCTION` 的 `sys.columns`、`sys.indexes`、`sys.index_columns`、`sys.default_constraints`、`sys.foreign_keys`、`sys.check_constraints`、`sys.triggers` 與 `SYS_B_UNIVERSITY`；未輸出憑證或寫入正式庫。

目標 `dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS` 有 16 欄；`RPT_SEQ int NOT NULL IDENTITY` 且為 clustered PK。唯一非叢集索引 `UK_SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS` 的鍵序是 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, MOE_AUTHORIZE, PROMOTION_TYPE, PROMOTION_STATUS, RANK)`。只有 `PROMOTION_TYPE nvarchar(50)` 可為 NULL，其餘 15 欄不可為 NULL；無 default、FK、check 或 trigger。唯一索引的事實不代替重匯與整批交易契約。

按共用來源主檔規則 `ACTIVE=Y`、`IS_OLD!=Y`，技專 65 校、高教 69 校各有唯一對應，缺校與有效多候選均為零。技專 `1036` 與高教 `0007` 在主檔各有兩筆歷史候選，但過濾後各只剩一筆；既有 `GetUniversityKey` 直接取第一筆的行為不可作本次參照判定。

## 契約與衍生邊界

- 重匯、部分既存與異常值的核定政策統一記於[契約](contract-candidate.md)；本文只保留唯讀來源與 schema 事實。
- raw 來源欄位、零值與四筆展開須逐列核對；正式 schema／參照快照、隔離 SQL、正式資料寫入分開驗證。後續實作與隔離結果見[驗收紀錄](acceptance-record.json)。
- 既存 [衍生 view](../../../../../../Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW.md)由 raw 重算比率，並將 `Pedagogical` 顯示成 `教學實務(技術報告)`，與原件 `教學實踐研究(技術報告)` 字面不同。本批核定只處理兩來源 raw，衍生 view 的計算及顯示等價性另案。
