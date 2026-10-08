# 教9 編制內專任教師平均支給數額 raw 匯入契約候選

狀態：**Gate 1 LOCKED（主 agent 已審查通過）**。共通流程依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)；候選版本及正式唯讀證據見 [來源盤點](source-assessment.md)。本契約只覆蓋核定來源的 raw 匯入，不代表正式庫寫入、衍生 view 或發布已完成。

## 核定來源與邊界

- 原件：`/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/第二次/教9.編制內專任教師平均支給數額與公立學校支給數額比較表.xlsx`，`工作表1`，SHA-256 `5b20e2e76c438fa0a54ea6d59bae5f35f8c899154a5c7cf142ebd2d7a2d20b2c`。`11410` 是交付批次，資料為 **114 學年度**。第 1 列為 15 欄表頭，第 2–101 列為 100 校資料。
- 目標為 `dbo.MOE_TEACHER_AVG_SALARY` raw；每校原列展開教授、副教授、助理教授、講師四筆，共 400 筆候選。其他年度、12/08 版、12/18 整包本身、衍生 view 與發布均不在本批；整包的人數欄只供版本差異佐證。
- 正式庫唯讀查得 16 欄、`RPT_SEQ int IDENTITY` 主鍵，唯一鍵 `(YEAR,DATA_SOURCE,UNIVERSITY_KEY,OFFICIAL_POST,TEACHER_KIND,CONTRACT_RANK)`。[schema 原始證據](formal-schema-readonly-snapshot.json)與[主檔對應摘要](formal-source-master-match.json)分別保存。正式庫原有 114 年 `MOE/In/Normal` 四職級各 100 筆，已與 12/18 單表展開值逐項核對零差；此事實只用於設計重匯驗收，不作本次正式寫入。

## 原件、Python 與 CLI 責任

- 教9須有獨立 JSON mapping，鎖定原件檔名、sheet、15 欄表頭、`[1..15]` 欄序、資料列號及 114 學年度。共用 Python 讀原件，產生單層表頭的平面 XLSX、轉換報告及 manifest，保存原件、mapping、產物 SHA-256、來源列號與逐格轉換證據。原件唯讀。未宣告欄轉換的既有 mapping 行為不變。
- Mapping 對四個原件比率欄明示**來源尺度為小數比率、輸出尺度為百分點**；Python 對合法來源數值乘 100、採 `AwayFromZero` 取兩位。本來源比率儲存格為 `General` 數值，並非已顯示的百分點；不可依值大小猜尺度，也不可按金額重算比率。輸出字串的表示規則：來源為整數 `1` 時輸出 `100`；來源含小數時保留兩位小數，即使結果為 `100.00`。這一規則與正式既存 `AVG_RATIO` 400 筆逐字串相同。[正式格式摘要](formal-raw-format-readonly-summary.json)。
- 共用欄轉換必須通用、由 mapping 宣告欄位、倍率、精度、捨入及字串表示，不設教9檔名／表冊分支。空白、非數字或無法轉換的值在平面 XLSX 保留原字面，在報告以來源列號、欄名、原值、原因記錄；不能讓這類資料值造成整批前處理失敗。轉換報告保留所有已轉換比率格的原值、結果及來源列號，供完整原值追溯。CLI 僅接受 mapping 所產生的約定平面格式及其 manifest／報告，校驗來源、mapping、結果雜湊；CLI 不再判斷原比例尺度或重算金額。
- CLI JSON process result 的問題列須保留原件 15 格字面、原始列號、四職級關係、狀態與原因；正常新增只在摘要計數。來源比率原字面由可信的轉換報告回溯，平面比率使用已統一的百分點字串。原件逐欄差異只允許上述明定的四個比率格轉換與 Excel 數字儲存格寫成文字格的表示差異。

## raw 映射

| 原件欄 | 用途／目標欄 |
| --- | --- |
| 學年度 | 必須為 `114`；raw `YEAR=114` |
| 設立別、學校類別、學校名稱 | 保留原值供來源對帳與問題列；非 raw 欄 |
| 學校代碼 | 依 `SYS_B_UNIVERSITY` 來源主檔查唯一 `UNIVERSITY_KEY`；保留原四碼及原列號 |
| 編制內/外、教師類別 | 本來源有效值須為 `編制內`、`一般教師`；raw `OFFICIAL_POST=In`、`TEACHER_KIND=Normal` |
| 四個專任職級平均支給數額 | 各職級一筆 `AVG_SALARY varchar(10)`；有效值為非負整數元，字串以千分位逗號顯示，與正式既存字串一致 |
| 四個與公立學校相較比率 | Python 已轉為百分點；各職級一筆 `AVG_RATIO varchar(10)`，合法數值非負、至多兩位小數，輸出精度與表示依上節；超過 100 可有效，不能擅自截為 100 |

四筆的 `CONTRACT_RANK` 依序為正式庫及既有 view 的**精確字面** `PROF`、`AP`、`Asst Prof`、`INSTRUCTOR`。使用者已核定 `OFFICIAL_POST=In`；舊 WinForms enum 的 `Prof`、`Associate Prof`、`Assistant Prof`、`Instructor` 是歷史差異，不用於新 CLI。新匯入固定值沿用舊 raw 匯入的待發布慣例：`DATA_SOURCE=MOE`、`NON_REGULAR_AVG_SALARY_SERIAL_KEY=1`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`；`TRX_DATE` 取交易時間，`NON_REGULAR_AVG_SALARY_KEY` 由 `SEQ_RPT` 配號，`RPT_SEQ` 由資料庫 identity 配號。正式庫 114 年既存 400 筆的 serial、`HAVE_DATA`、`TRX_USER_KEY`／serial 皆與此一致，但 `ACTIVE=Y`；這是已發布資料與新 raw 待發布狀態的差異，重匯忽略時不得改動 `ACTIVE`。正式庫固定欄唯讀彙總見[既存 raw 摘要](formal-existing-raw-readonly-summary.json)。目標雖容許金額／比率 NULL，本契約有效列不寫 NULL。

## 驗證、重匯與結果

- 金額空白、非整數、負值或超出 `varchar(10)` 表示範圍；比率空白、非數字、負值、非已統一百分點格式或超出欄長；分類空白／未知、學校代碼空白／查無或歧義，均**拒絕該原件列的四職級**，保留原列與原因，其餘有效原列繼續。某一職級無效時不可只插入同原列其他三職級。核定原件目前沒有這些異常。學校查詢採來源主檔 `ACTIVE=Y` 且非舊校、右補四碼比對；SBRD `CURRENT` 僅為顯示狀態，不篩來源主檔。
- 原件版本、sheet、欄序、年度、mapping、manifest、來源或平面產物雜湊、轉換報告完整性不符時，屬**結構／來源契約錯誤**，整批拒絕、零寫入。來源內兩個原列解析成相同自然鍵時，在寫入前整批拒絕並回報兩原列號；這是主 agent 的防錯設計推導，不是使用者逐列異常裁定。來源資料只有 100 個不同校碼，正式參照對應 100 筆且無碰撞。
- 同自然鍵 raw 已存在則**忽略且不更新**；部分既存只新增缺少職級。比較既存 `AVG_SALARY`／`AVG_RATIO` 的原字串與欲寫字串，有差時保留既存值並在 process result 指出欄位差異；不可默默覆蓋。完整重匯應新增零筆、忽略 400 筆。只對缺列配 `SEQ_RPT`，在同一 SQL 交易完成查重與新增；故障時待新增列全部回滾，既存資料與業務序號不變，修復後可重試。資料庫 identity 失敗配置空號不要求回補。
- `--target json` 預覽為零寫入，正常有效列標準備中而非已寫。`--target mssql` 以實際交易結果回傳；SQL 失敗非零 exit，但仍輸出可核對的回滾結果，不把待寫列說成已成功。SQL 模式結果只寫 stdout；JSON 預覽可選新檔輸出，避免交易後輸出檔案失敗。
- CLI JSON 頂層至少含來源、交易狀態、`totals` 與 `issues`。`totals` 按原列及展開職級分別計數新增、忽略、拒絕、回滾及既存值差異，總數守恆。`issues` 依原件列號穩定排序，列出**被忽略、拒絕或因 SQL 故障回滾的原列**，每項含來源 SHA、sheet、原列號、原件 15 格、四職級的實際狀態與中文原因；既存值差異指明金額或比率欄。SQL 故障後本批待新增的職級在相關原列 `issues` 中標 `rolled_back` 與原因，不得只提供總數。正常成功新增的原列只計入摘要，不展開到 `issues`。結果不含憑證或正式庫逐校既存金額。

## 七階段與驗收案例

| 階段 | 教9責任 |
| --- | --- |
| `ReadSource` | 唯讀接收約定平面 XLSX、manifest、轉換報告與 mapping 身分 |
| `Validate` | 核對核定原件 SHA、sheet、15 欄、100 原列、列號、年度、平面／mapping／報告雜湊；結構錯誤整批停止 |
| `ApplyBusinessRules` | 驗分類、金額及已統一百分點格式；無效原列四職級皆拒絕並保留原因 |
| `ShapeTarget` | 每有效原列展成正式字面四職級 raw 候選；保留原格、轉換格與原列對應 |
| `PrepareWrite` | 查唯一來源學校 key；缺漏／歧義逐原列拒絕；來源內鍵碰撞整批拒絕 |
| `Commit` | 一個交易查自然鍵、忽略既存、配號補缺列；故障全部回滾 |
| `ProjectResult` | 輸出摘要與按原列分組的 `issues`，反映真實寫入／忽略／拒絕／回滾及差異 |

Gate 2 至 Gate 4 至少驗：通用 Python 欄轉換的獨立案例（整數 `1→100`、小數、接近 1 轉成 `100.00`、兩位 `AwayFromZero`、空白／非數字保留與原因、未宣告 mapping 不變），原件 100 列逐欄對平面與轉換報告；可編譯骨架、逐案 assertion RED 及 Expected Graph 後才填充；CLI 格式／來源／hash／年度拒絕與四職級完整映射；正常來源 400 raw 的獨立原件 oracle 對 JSON、隔離 SQL **逐列逐欄字串**核對；正式 schema/參照快照與隔離庫分開標示；JSON 預覽零寫入；帶既存資料的完整重匯、部分既存只補缺與不同值保留；無效列只跳該原列四職級、其餘新增；來源內碰撞、真實 SQL 故障回滾及 retry。正式庫只允許唯讀證據，本批驗收不寫正式資料。
