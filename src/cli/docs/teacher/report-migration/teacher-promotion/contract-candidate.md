# 教7 專任教師升等通過人數及其通過比率匯入契約草案

狀態：**Gate 1 LOCKED（主 agent 已審查）**。來源、年度、依自然鍵忽略既存細目並只新增缺少細目、未知非空升等方式寫 `Unknown`、指定異常整批拒絕，以及本批只驗兩來源 raw 匯入，均經使用者核定。契約鎖定後進 Gate 2 前處理與真實 Behavior RED；fill 前須再由主 agent 審查。共通流程依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)，原件與正式 schema 的唯讀事實見 [source-assessment.md](source-assessment.md)。

## 核定範圍與權威

- 本批來源為 `local-imports/11410/資訊公開/技專/第三次/教職類/113技專教7.專任教師升等通過人數及其通過比率.xlsx`（`工作表1`，SHA-256 `50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152`，167 資料列）及 `local-imports/11410/資訊公開/高教/第三次/教職類/113-高教教7.專任教師升等通過人數及其通過比率.xlsx`（`工作表1`，SHA-256 `06ec22601ee05bb23f21f111c130c2f79009d5a235c1bff1170ea1be9720b63a`，145 資料列）。兩檔第 1 列為九欄表頭，第 2 列起為 **113 學年度**資料；`11410` 是交付批次，不是資料年度。
- 第一次與第二次版本只供修訂差異核對；112、114 資料年度及其他來源不屬本批。目標為 `dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS` raw 表；**本批只完成兩來源 raw 匯入**，衍生 view 驗收另案。
- **已核定重匯政策**：以正式 unique 索引的自然鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, MOE_AUTHORIZE, PROMOTION_TYPE, PROMOTION_STATUS, RANK)` 判斷每筆 raw 是否已存在。同鍵列忽略、不更新；即使既存 `COUNT` 與本次來源不同，仍按鍵忽略，既存數值不變。同一原件列四筆中僅部分存在時，在**單一交易**只新增缺少的細目；完整重匯四筆均忽略。每次結果分列報告來源列數、展開列數、新增列數、忽略列數及既存 `COUNT` 不同的忽略列數，且新增加忽略須等於展開列數。故障須使本批新增全部回滾，既存資料不變；修正後 retry 依同一政策補入缺少細目。
- **兩來源單批原子性**：一次 CLI 匯入必須同時接收技專及高教各一組平面 XLSX／manifest，各自驗來源、mapping 與原件逐格對應，再合併 312 原列及 1,248 raw 細目。兩來源共用一個資料庫交易；任一來源無效或任一 SQL 步驟失敗，均不留下另一來源的新列。JSON 預覽同時呈現兩來源，零資料庫寫入。此邊界是主 agent 依使用者核定的兩來源範圍審查的設計補充，另立新增 Behavior RED 證據，不回填原 18 案快照。
- 下列舊 WinForms 行為是遷移依據，不自動等同已核准的新錯誤處理、重匯或發布政策。正式表的 `RPT_SEQ` 是 identity 且有 PK；另有唯一索引鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, MOE_AUTHORIZE, PROMOTION_TYPE, PROMOTION_STATUS, RANK)`。raw 表 16 欄，只有 `PROMOTION_TYPE` 可為 NULL；數量欄為 `int`，不存比率。既存 view 由數量重算比率。

## 來源至 raw 的確定映射

每個來源均應有獨立 JSON mapping，精確指定 `工作表1`、單層九欄表頭、第 2 列起的資料範圍、原欄序及來源列追溯。共用 Python 對已平面的兩檔仍須產生約定平面 XLSX、轉換報告及來源／mapping／產物雜湊 manifest；只處理來源格式，保留數值與文字原義。**高教升等方式的 14 個尾端空白原值須完整保留在 Python 平面產物，Python 不得靜默 trim；CLI 在代碼比對時依 legacy `Trim()`，JSON 預覽與證據同時保留原文字及映射後代碼。**

| 原件欄位 | raw 投影或用途 |
| --- | --- |
| `學年度` | `YEAR=113`，兩來源原值皆為文字 `113`，目標 `int` |
| `學校代碼` | 來源 master `SYS_B_UNIVERSITY` 唯一查得 `UNIVERSITY_KEY`；保留原四碼供追溯 |
| `學校名稱` | 來源對帳，不覆蓋學校主檔 |
| `是否為教育部全部授權自審學校` | 已見 `是→MOE_AUTHORIZE=Y`、`否→N` |
| `升等方式` | `PROMOTION_TYPE` 依下列既有代碼表 |
| `申請升等人數` | 一筆 `PROMOTION_STATUS=A, RANK=-, COUNT=原值` |
| `升等教授／副教授／助理教授人數` | 三筆 `PROMOTION_STATUS=B`，`RANK` 依序 `Prof.`／`A.P.`／`Asst.Prof.`，`COUNT=各原值` |

每一原件列展開四筆 raw，包含數量為零的筆數；本批預期 312 來源列、1,248 raw 列。既有升等方式代碼：`專門著作→AcademicWork`、`專門著作(學術)→AcademicWork-Academic`、`專門著作(教學實踐研究)→AcademicWork-PedagogicalPractice`、`教學實踐研究(技術報告)→Pedagogical`、`學位論文(文憑送審)→Thesis`、`技術研發(技術報告)→AppliedTech`、`文藝創作展演(作品及成就)→ArtWork`、`體育競賽(作品及成就)→Sports`。核定原件實際只含其中七種；**未知但非空的升等方式寫 `Unknown`**，沿用既有 importer 回退值，仍須保留原件文字與列號供對帳。空白或去除邊緣空白後為空的方式整批拒絕。

舊 importer 依檔名給技專 `DATA_SOURCE=TVEDB`、高教 `HEDB`；每筆 `TEACHER_PROMOTION_SERIAL_KEY=1`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`，`TRX_DATE` 取交易時間，`TEACHER_PROMOTION_KEY` 取 `SEQ_RPT`。本草案沿用其 raw 表示作測試候選；`RPT_SEQ` 由資料庫 identity 配號，不以原件列號或舊 DataTable 自增欄配號。來源列號與 A／三個 B 展開位置須留在轉換報告、manifest 及 CLI 預覽，供 SQL 對帳。

來源主檔查詢按既有共用規則保留原學校代碼，限 `ACTIVE=Y`、`IS_OLD!=Y` 並要求唯一候選；正式唯讀查證顯示 134 校各唯一。不得以 SBRD 的 `CURRENT` 顯示狀態篩除來源身分。兩來源四個數量欄均為非負整數，技專在 Excel 中為文字、高教為數值；目標皆為 `int`，無小數精度或比率欄。已觀察到的零值有效，不可省略零值 raw 列。升等方式空白、授權欄非 `是／否`、任一人數缺值、非整數或負值時，整批拒絕，附原列號與原因；不補值、不跳列。來源／manifest 雜湊或結構不符、缺校或有效多候選亦整批拒絕並指出來源列。原件中不存在這些異常。

## 七階段責任與讀寫界線

| 階段 | 職責候選 |
| --- | --- |
| `ReadSource` | 同一次命令只讀兩組約定平面 XLSX／manifest，各自驗核定來源的追溯與雜湊 |
| `Validate` | 兩來源均通過表頭、欄數、資料列、來源列號與年度後才進下一階段 |
| `ApplyBusinessRules` | 驗數量及授權／升等方式值，按核定政策處理異常 |
| `ShapeTarget` | 每原件列轉 A＋三個 B raw 表示，附來源行追溯 |
| `PrepareWrite` | 唯讀查學校 master 唯一 key，組預覽與待寫計畫 |
| `Commit` | 兩來源合併為單一交易，依自然鍵忽略既存、只對缺少細目配 `SEQ_RPT` key 並寫入 raw；僅此階段可寫庫 |
| `ProjectResult` | 回傳來源／展開／新增／忽略／既存 `COUNT` 不同的忽略筆數與錯誤 |

## 已核定政策與驗收案例

- **異常值**：未知但非空的升等方式寫 `Unknown`；空白升等方式、授權欄非 `是／否`、任一人數缺值、非整數或負值，整批拒絕且標出來源列號。核定原件實際沒有這些異常，仍需契約測試。**來源內自然鍵碰撞整批拒絕**是由完整原列追溯要求導出的 fail-closed 錯誤處理，避免兩個原列映射到同一 raw 身分；它與正式庫既存自然鍵忽略政策分開判定。解析主檔後再按正式 `UNIVERSITY_KEY` 檢查一次，同一 `DATA_SOURCE` 的不同校碼若指到同一 key 亦須在寫入前拒絕並列明兩個原列號；跨 `DATA_SOURCE` 的同一 key 仍是不同自然鍵。
- **衍生 view**：本批已核定只完成 raw 匯入；`OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW` 的比率、學校 join 與顯示驗收另案。view 將 `Pedagogical` 顯示為 `教學實務(技術報告)`，與原件字面不同；不得直接宣稱表示相等。

至少驗：兩份原件各自的 mapping 與全列追溯；錯來源／sheet／表頭／雜湊拒絕；文字與數值整數、尾端空白原值保留與 CLI trim 映射、零值、七種方式、未知非空方式、空白方式／異常授權／缺值／非整數／負值／來源內重複自然鍵整批拒絕及原列號；312 列對 1,248 raw 列的獨立原件 oracle 逐欄核對；正式 schema／學校參照快照與隔離 SQL 分開；JSON 預覽零寫入；保留既存資料完整重匯四筆均忽略，部分既存僅新增缺少細目，既存 `COUNT` 不同仍忽略且不更新，結果筆數守恆；第二來源驗證失敗時第一來源零寫入，兩來源共用交易的真故障 rollback、既存資料不變與修正後 retry。對帳須核對每個來源列的四個 raw 值、鍵、identity、筆數與四欄合計，不能只比總數。未驗年度、衍生 view、正式庫寫入及發布不得因 raw 驗收而宣稱完成。
