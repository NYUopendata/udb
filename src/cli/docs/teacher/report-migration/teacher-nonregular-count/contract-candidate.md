# 教11 編制外專任教師數及其比率 raw 匯入契約候選

狀態：**Gate 1 LOCKED（主 agent 已審查通過）**。共通程序依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)；原件 SHA、版本比對、舊行為及正式庫唯讀事實見[來源盤點](gate1-source-assessment.md)。本契約僅涵蓋 114 學年度 `dbo.MOE_NON_REGULAR_TEACHER_STATISTICS` raw 匯入；112／113 年、`教11-測試.xlsx`、其他來源版本、衍生 view、正式庫寫入及發布不在本批。

## 核定來源與列處理

原件根目錄為 `/home/cys/external/plan-work/匯入資料`。三份皆須唯讀、逐份鎖 SHA，任何一份缺失或 hash 不符都拒絕整批；同值的多列表頭版本不能代替核定檔。

| 來源 | 核定檔案／工作表 | SHA-256 | 原列及用途 |
| --- | --- | --- | --- |
| 技職司主檔 | `11410/資訊公開/教育部/技職司/教11. 教育部技職編制外專任教師數及其比率-以「校」統計(每年10月).xlsx`／`工作表1` | `fd04033afcfaf4a34b2c6110fb2b33e723fb3a1fa8b91c3448fddbc9635dd9e9` | 第 2–220 列，219 列、73 校 × 3 類 |
| 高教司主檔 | `11410/資訊公開/教育部/高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月).xlsx`／`工作表2` | `fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc` | 第 2–223 列，222 列、74 校 × 3 類；其中 1125 三列被修正覆蓋，1195 三列依核定排除 |
| 高教司修正檔 | `11410/資訊公開/教育部/高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月) - 修正.xlsx`／`工作表1` | `67ccc74cec06ffc644b84ee0984510e17c3747bbcf1f7d50dac0ce9d84a6ca52` | 第 2–7 列，6 列、2 校 × 3 類；1125 三列覆蓋主檔同鍵，1085 三列新增 |

三份原件共 447 個有值來源列，依上述來源版本政策形成 441 個有效 raw 候選：219 技職＋222 高教主檔－3 個被覆蓋的 1125 主列－3 個 1195 排除列＋3 個新增 1085 修正列。原始主檔與修正檔的學校代碼、教師類別構成覆蓋鍵；校碼以原字面保留，業務比較按四碼校碼。修正檔只能覆蓋同一高教來源的對應鍵，不得覆蓋技職列。來源內其餘重複鍵、同一校碼解析至不同主檔 key，或修正檔出現未核准的新鍵，皆視為來源版本偏移而整批拒絕。`1195` 是使用者明示排除的**三個高教主檔原列**，不是一般學校代碼黑名單；不得因此排除未來另案的 1195 或變更 `SYS_B_UNIVERSITY`。排除與覆蓋均由 CLI 業務階段處理，結果須完整保留原列與原因。

## 輸入、欄位及目標表示

每份來源各有 JSON mapping，指定精確檔案 SHA、工作表、單列第 1 列表頭、第 2 列起的上列數及 13 欄位置／輸出表頭。共用 Python 只核對及攤平結構，產出三份約定平面 XLSX、轉換報告及含原件／mapping／產物 SHA-256 的 manifest；所有 447 原列，包括 1125 舊列與 1195 三列，都須出現在平面產物並保留原檔、工作表、原列號、完整 13 格與欄位對應。修正檔下方格式化空白列不算資料列。Python 不排除 1195、不覆蓋 1125、不更改或計算比率。CLI 只收三份約定產物及其追溯資料，不回頭猜測原件表頭、讀原始 Excel 或接受同值替代版本。

| 原件欄位 | CLI raw 行為 |
| --- | --- |
| `學年度` | 必須為 114；寫 `YEAR=114` |
| `設立別`、`學校類別`、`學校名稱` | 只供原列追溯與獨立對帳，不覆寫學校主檔 |
| `學校代碼` | 核定原件實有四位 ASCII 大寫英數校碼（含 `1R02` 類型），須原樣保留；短碼、小寫、分隔符、超四位等合成異常整批拒絕，不補零。以來源身分查 `SYS_B_UNIVERSITY` 唯一 `UNIVERSITY_KEY`；缺失或歧義整批拒絕，不用 SBRD `CURRENT` 顯示狀態篩選 |
| `教師類別` | `專案教學人員→Project`、`專業技術人員→Technical`、`專業技術教師→TechnicalTeacher`；其他值整批拒絕 |
| `專任教師數(不含其它教師)` | `REGULAR_TEACHER int`，必填非負整數 |
| `編制外總數` | `NON_REGULAR_TEACHER int`，必填非負整數 |
| `編制外教授`、`編制外副教授`、`編制外助理教授`、`編制外講師` | 分別寫 `NON_REGULAR_PROF`、`NON_REGULAR_AP`、`NON_REGULAR_ASST_PROF`、`NON_REGULAR_INSTRUCTOR`，必填非負整數 |
| `編制外專任教師比率%` | 原值已是百分點，不再乘 100；原件 XML 數值字面可能是科學記號，如 `7.8003120124804995E-2`，平面原格照字面保留。CLI 解析其十進位數值，依舊 `Percent` 以 `AwayFromZero` 取小數二位，移除不必要的尾端零和小數點，以一般十進位字串寫 `NON_REGULAR_RATIO varchar(6)`；不可將科學記號、空字串或截斷值直接寫入目標 |

來源列四職級合計與總數、比率公式目前逐列相符，Gate 4 須獨立對帳；舊匯入未強制這兩個公式，不把它們新增為寫入拒絕規則。比率需能被十進位解析且寫入表示長度 ≤6；負值、超長、空白、非數字及六個人數欄非非負整數，均為整包驗證失敗，零寫入並指出來源列／欄／原值。對已被覆蓋或明確排除的原列仍保留完整原值及處理原因，但不把它們送入 raw 候選模型。

正式 `HEIP_114_PRODUCTION` 唯讀 `sys.*` 查得目標 19 欄：`RPT_SEQ int IDENTITY` 主鍵；唯一鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, TeacherType)`；比率 `varchar(6) NOT NULL`；`TeacherType varchar(25) NULL`、預設 `'-'`；無 FK 或 check constraint。CLI 有效列一原列對一 raw，`DATA_SOURCE=MOE`、`NON_REGULAR_TEACHER_SERIAL_KEY=1`、`HAVE_DATA=Y`、新列 `ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`。`NON_REGULAR_TEACHER_KEY` 用 `SEQ_RPT` 於交易內配 12 字元業務鍵，`RPT_SEQ` 交 SQL identity，`TRX_DATE` 取交易時間並符合 `varchar(19)`。正式 114 `MOE` 已有 441 列、三教師類別各 147，`ACTIVE=Y`；這是唯讀參照，不能視為本批已匯入或驗收。

## 七階段職責與交易

| 階段 | 教11責任 |
| --- | --- |
| `ReadSource` | 接收三份已經 JSON mapping＋共用 Python 處理的平面 XLSX、各自轉換報告／manifest；原 Excel 保持唯讀 |
| `Validate` | 驗原件 SHA、sheet、13 欄、精確列區間、年度、mapping／產物 hash 及逐列追溯；任一結構錯誤整包停止 |
| `ApplyBusinessRules` | 先依核定鍵標示高教 1125 被覆蓋與 1195 排除，再將修正檔的 1125／1085 納入；驗有效列分類、非負整數、比率，保留所有 447 原列的命運 |
| `ShapeTarget` | 每一有效原列形成一筆 19 欄 raw 候選，固定 `MOE`、三種 `TeacherType` 代碼及比率表示；來源描述欄不入 raw |
| `PrepareWrite` | 唯讀查來源主檔唯一學校鍵，確認 441 個正式自然鍵無碰撞，查既存同鍵的業務值差異；任一異值整包拒絕 |
| `Commit` | 三份來源視為同一教11 批次、單一 SQL 交易；只對缺鍵列配業務鍵並新增，已存在且同值者忽略；SQL 失敗完整 rollback、既存及業務序號不變並可 retry |
| `ProjectResult` | JSON 分來源、原列號呈現 `ready`／`written`／`ignored`／`superseded`／`excluded`／`rejected`／`rolled_back` 與原因、總數守恆；新增正常列可摘要，但被覆蓋、排除、忽略、拒絕與回滾列須有完整原列 |

「同鍵同值」比對 `REGULAR_TEACHER`、`NON_REGULAR_TEACHER`、四職級整數及標準化後的比率數值，並核對 serial=1、`HAVE_DATA=Y`；`ACTIVE`、業務鍵、identity、`TRX_DATE` 及交易使用者是既存列的狀態／稽核欄，不因既存 `ACTIVE=Y` 判為異值。同值忽略時既存所有欄位均保持原值，尤其不得將 `ACTIVE=Y` 改回 `N`；異值報差異欄與既存／候選值，整包拒絕且零寫入。部分既存時只新增缺列，不改既存列。來源內鍵碰撞不同於庫內同鍵，整包拒絕並列出各原件列號。

`--target json` 只做零寫入預覽，`--target mssql` 交易後報實際結果；不能把預覽標成已提交。process result 至少列來源 SHA、sheet、原列號、完整 13 格、修正對應的兩個原列位置、排除／覆蓋原因、狀態、欄位差異與各來源及整包筆數。結構／資料／參照或異值錯誤在交易前拒絕；SQL 故障回滾後標明待新增列 `rolled_back`，不得將未提交列回報 `written`。任何問題列不得只留校碼或摘要。來源檔、mapping 與轉換報告的原始敏感資料留本機核准位置；提交只放必要摘要及證據索引。

## Gate 2–4 驗收條件

1. 三份核定原件各自經 JSON mapping 與共用 Python，對 447 原列及 13 格逐欄核對平面產物、原列位置、轉換報告及 SHA manifest；核定以外檔案、錯 sheet／表頭／欄序、錯 hash 或未經 Python 的原檔均拒絕。
2. 有效來源命運為 441 raw、3 個高教主檔 1125 `superseded`、3 個高教主檔 1195 `excluded`；1085 修正新增三列。Python 保留 1195 原列；CLI issues 保留三列完整原值與使用者核定排除原因。來源內重複、未知修正鍵與缺失參照等合成異常案例均明確失敗，零寫入。
3. 獨立於受驗 Python 和 mapping 的原件 oracle 對 441 raw 的鍵、6 個整數欄、二位比率與固定欄逐列核對 CLI JSON 及隔離 SQL，另核 447 來源列的命運、筆數與合計。正式 schema／參照查詢、模擬庫與隔離 SQL 證據分開標示；正式庫只讀、零寫入。
4. 在隔離庫首匯 441 筆；保留既存資料重匯預期新增 0、忽略 441、既存 `ACTIVE` 等欄全不變。部分既存只補缺列；同鍵異值拒絕整包且既存不變。真 SQL 故障完整 rollback、`SEQ_RPT` 等業務序號及既存資料不變，修正後 retry 成功。JSON 預覽零寫入；來源錯誤及校碼／教師類別碰撞各有可追原列的結果。

Gate 2 需建立可編譯 stub、Expected Graph 與有效 Behavior RED，經主 agent 審查後才可填充實作；Gate 4 才能把 Python、CLI 與隔離 SQL 驗收標為完成。本契約不把正式唯讀對帳當成端到端驗收。
