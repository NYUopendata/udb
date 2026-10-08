# 教10 編制外專任教師平均支給數額 raw 匯入契約候選

狀態：**Gate 1 LOCKED（主 agent 已審查通過）**；尚未進入功能填充。共通流程依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)，版本差異與正式庫唯讀事實見[來源盤點](source-assessment.md)。

## 來源與邊界

- 使用者核定兩個 **114 學年度整包**原件。TVEDB：`/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/1209/(1階)教10(技職悅音)-回填1209.xlsx`，sheet `教10`，SHA-256 `e192ae61b5e8145ddca0e83ab98a057459367664fc13ea39012ac715835138e8`，第 7–125 列共 119 原列。HEDB：`/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/高教司/1222/1141219-【教10】114.10期-校庫教8(校庫順序)轉資訊平台-教10@@1219.xlsx`，sheet `★教10-給校庫 (修正)`，SHA-256 `bee5a1268928039652434e4afb0fdb307e834497d95cb9fda9c76b3498dc43bf`，第 5–152 列共 148 原列。`11410` 為交付批次；不是 114 年 10 月資料列。
- 目標 `dbo.MOE_TEACHER_AVG_SALARY` raw；一個來源列含一校一教師類別，展開 `PROF`、`AP`、`Asst Prof`、`INSTRUCTOR` 四筆。兩來源合計 119＋148 原件列、476＋592 筆 raw 候選。`DATA_SOURCE` 依來源分為 `TVEDB` 與 `HEDB`，`YEAR=114`，`OFFICIAL_POST=Out`。使用者核定本次**只驗 114 年兩原件 raw**；112／113 年、衍生 view、正式庫寫入及發布均另案。
- 正式表 16 欄、`RPT_SEQ int IDENTITY` 主鍵，唯一鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, OFFICIAL_POST, TEACHER_KIND, CONTRACT_RANK)`。`AVG_SALARY` 與 `AVG_RATIO` 是可空 `varchar(10)`；本契約以有效表示另行限縮，不因表欄可空就默認空白有效。新 raw 固定值：serial=1、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`；既存正式 raw `ACTIVE=Y`，忽略時不得改動。`SEQ_RPT` 配業務鍵，`TRX_DATE` 取交易時間。

正式結構沿用[教9 schema 唯讀快照](../teacher-private-inside-salary/formal-schema-readonly-snapshot.json) SHA-256 `3468f69eb18bc41960663494392df636a25d7d99597714d317caeb501a096cbb`；教10重新執行七組 `sys.*` 查詢逐列相同。來源主檔與既存 raw 的查詢、計數、逐格比對摘要見[教10正式唯讀證據](formal-readonly-evidence.json) SHA-256 `67256a8bca4ae44a40705eadbe5b1e9ebb003d1862d90000fb999f42792bef85`。這是正式**唯讀**證據；後續隔離 SQL 驗收須另行執行。

| 來源 | 來源表示與核定原件統計 | raw 固定／數值表示 |
| --- | --- | --- |
| TVEDB 技職 | 119 列，476 職級；金額均為整數元；比率 195 個 0、281 個正百分點（其中 160 個 100） | `DATA_SOURCE=TVEDB`、`YEAR=114`、`OFFICIAL_POST=Out`。金額原值 0、比率原值 0 各自轉 `無`；正金額以元整數千分位字串，正比率 `AwayFromZero` 取兩位並移除尾端 0 與小數點；`100→"100"`，例如 Excel 浮點尾差 `89.059999...→"89.06"` |
| HEDB 高教 | 148 列，592 職級；389 組金額／比率 `無/無`，203 組數值金額／比率（比率 182 個 100、21 個小數） | `DATA_SOURCE=HEDB`、`YEAR=114`、`OFFICIAL_POST=Out`。原件 `無` 原字面保留；數字金額採同一千分位表示，數字比率已是百分點、`AwayFromZero` 取兩位並移除尾端 0；`100→"100"`，例如 `98.5→"98.5"` |

兩來源其餘新 raw 固定欄相同：`NON_REGULAR_AVG_SALARY_SERIAL_KEY=1`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`。`RPT_SEQ` 由 SQL identity 配，`NON_REGULAR_AVG_SALARY_KEY` 由 `SEQ_RPT` 在交易中配，`TRX_DATE` 用交易時間且符合 `varchar(19)`。`AVG_SALARY`／`AVG_RATIO` 有效字串均須在 `varchar(10)` 內；核定來源無 NULL 或空白，目標表可空不代表本契約寫 NULL。核定來源的所有數值金額皆整數；若異常合成測資給小數金額，舊 `AvgSalary` 會 `AwayFromZero` 取元整並加千分位，此情況與核定原件驗收分列。

## 七階段職責候選

| 階段 | 教10責任 |
| --- | --- |
| `ReadSource` | 唯讀核定原件；每來源經獨立 JSON mapping、共用 Python、平面 XLSX、轉換報告與 manifest，再交 CLI；技職 mapping 明定略過表頭後兩列說明 |
| `Validate` | 核來源 SHA、sheet、表頭、年度、資料範圍、各產物雜湊與列號；結構不符整批停止 |
| `ApplyBusinessRules` | 驗三種教師類別及四組金額／比率；高教 `無/無` 合法，技職 0 每格依法轉換；必填與數值錯誤整批拒絕 |
| `ShapeTarget` | 每有效原列展四職級；技職／高教分別標 `TVEDB`／`HEDB`，分類轉正式代碼；技職每個 0 值各自轉 `無`，保留原列與原格 |
| `PrepareWrite` | 依現行來源主檔解析學校、檢查同源碰撞；0007 舊 key 正式既存不當成新 key 重複 |
| `Commit` | 每來源獨立一個 SQL 交易，在交易中檢查既存、按核定重匯政策寫缺列；該來源故障完整 rollback 並可 retry |
| `ProjectResult` | JSON `issues` 按原件列號分組，列忽略、驗證失敗、回滾原列的四職級狀態與原因；正常新增只計摘要 |

兩份核定整包均為 14 欄：第 1–6 欄依序學年度、設立別、學校類別、學校統計處代碼、學校名稱、教師類別，第 7–14 欄是教授／副教授／助理教授／講師各金額與比率。高教代碼表頭作「統計處學校代碼」。核定原件**沒有**編制內／外欄；`OFFICIAL_POST=Out` 由本表冊及核准來源契約固定，而非杜撰第 15 欄。技職第 2–4 列是三層表頭，第 5 列是單獨年度標記，第 6 列是比率格式說明，第 7 列才是資料；高教第 2–4 列是三層表頭，第 5 列即資料。JSON mapping 應明定來源資料起點及必須略過的第 5–6 列，共用 Python 以通用規則處理，不能依「教10」名稱硬寫分支；原列號及略過原因留轉換報告。`設立別`、`學校類別`、`學校名稱` 是來源追溯欄，不入 raw。

分類：`專案教學人員→Project`、`專業技術人員→Technical`、`專業技術教師→TechnicalTeacher`。來源比率已是百分點；Python mapping 明示輸出百分點，不依數值大小推斷或再次乘 100。原件金額為元；正式既存非零金額存千分位字串，比率存至多兩位小數或整數字串。使用者核定高教原件 `無/無` 保留文字，技職 195 組 `0/0` 轉目標 `無/無`。依使用者「按照原本舊程式處理」的後續裁定，技職對每一職級的金額 0 與比率 0 **逐格獨立**轉 `無`，所以將來有 `0/非0` 或 `非0/0` 時只轉其中的 0，不另設成對拒絕。此業務值轉換放在 CLI 的 `ApplyBusinessRules/ShapeTarget`；Python 只依 mapping 攤平來源表頭與欄序，平面產物保留原 0，轉換報告與 process result 保留原列及原格。正式 raw 比率可能超過 100，不能在 raw 階段套報表 view 的顯示截頂規則。

高教 `無/無` 直接作有效 raw 文字，不改為 0。高教單邊金額 `無`、比率有效數字符合舊 `AvgSalary` 可接受表示；若比率是 `無` 而金額非 `無`，不屬使用者核定的成對 sentinel，依舊 `Percent.Parse` 對非數字比率的失敗行為整批拒絕。核定來源的 `無` 均成對，單邊情境只作未來異常驗收。

舊匯入依 `hasPercentSign` 判斷比率是否乘 100，先 `AwayFromZero` 取兩位；本次兩核定整包的比率表頭有 `(%)`、值已是百分點，CLI 對已平面化的比率只做至多兩位驗證與正式字串表示，不再按原表頭選尺度。原件含 Excel 浮點儲存值時，輸出規則以十進位百分點取兩位並保留可回溯原格。舊 WinForms 只讀 workbook 第一張 sheet，高教核定 sheet 是第二張；選 sheet 必須由 mapping 精確指定。舊程式選單表時把 0 轉 `無`，直接讀本次高教整包的 `無` 比率則會失敗；本段直接保留 `無/無` 是使用者明示核准的來源差異。

## 寫入、錯誤與結果

使用者核定一般自然鍵重匯：同鍵已存在則忽略並保留既存值，`AVG_SALARY`／`AVG_RATIO` 不同須回報欄值差異；原列四職級部分既存時，只補不存在的職級。隔離庫先各匯一次後，各來源完整重匯預期 TVEDB 新增 0／忽略 476、HEDB 新增 0／忽略 592；正式既存庫因 0007 歷史 key 例外不符合 HEDB 這個數字，必須分開敘述。

**交易界線已核定**：TVEDB 與 HEDB 各是一個 CLI `import` invocation，各用自身的 JSON mapping、平面產物及 manifest，也各自是一個 SQL transaction。某來源的結構／資料驗證／SQL 失敗，只拒絕或回滾該來源，**不回滾另一來源**已提交的交易；兩來源的整體驗收摘要再彙整 119＋148 原列。下文「整批」皆指單一來源批，非兩份檔案共同交易。

`--target json` 為零資料庫寫入預覽；`--target mssql` 以交易後狀態輸出。process result 的 `totals` 分來源列與職級計數新增、忽略、驗證失敗、回滾、既存值差異；`issues` 依來源、原件列號排序，對被忽略、驗證失敗或 SQL 故障回滾的原列列出原件 14 格、四職級及每個職級的實際狀態／原因，並標示既存值不同的欄位。正常新增只在摘要計數；被忽略列不得改動既存 `ACTIVE=Y`、金額、比率或鍵。整批資料驗證失敗時，結果不得把未嘗試寫入的正常列標成已成功。

隔離 Gate 4 為對獨立原件 oracle 逐欄比對，可在 `--target json` **明示** `--preview-rows`。這時額外輸出候選 raw 的固定欄與金額／比率，並帶原件列號；詳細 JSON 僅留 `.local`，提交 SHA 與摘要。預設 process result 仍只給正常列摘要及問題列 `issues`；`--target mssql` 禁用此選項。此為驗收介面，不改寫入語意或正式庫資料。

必填空白、負金額、非數字金額、負比率或非數字比率，依舊 handler 在全批 Validate／建實體階段失敗而不進 bulk insert 的語意，於新 CLI 寫入前整批拒絕、零寫入，CLI 非零 exit，`issues` 指出所有可辨認的問題原列與欄名、原值及原因。舊 WinForms 最外層會吞例外，不作新 CLI 的錯誤結果契約。來源／mapping／產物雜湊或表頭／資料範圍結構不符，也整批拒絕。資料庫交易失敗則完整 rollback、保留既存與業務序號、允許 retry；`issues` 將待新增職級標為回滾並保留原因。

使用者另行核定未知非空教師類別，或學校參照查無／歧義時，**只跳過該原件列的四個職級**，`issues` 保留原列、四職級拒絕狀態及原因，其餘有效原列照常匯入。這不同於上段金額／比率無效的整來源批拒絕。舊 `TeacherType.FromValue` 對未知非空文字回空代碼、舊學校查無多半延到 bulk 才失敗；逐原列跳過是使用者核准的新 CLI 政策，不宣稱與舊處理等價。

使用者已裁定歷史鍵：高教 `0007` 的 8 筆正式既存 raw 綁舊 `UNIVERSITY_KEY=0000000A4983`，來源主檔現行 lookup 回新 `UNIVERSITY_KEY=00001820B2E6`。新 CLI **依現行新 key 新增 8 筆**；正式唯一鍵以 `UNIVERSITY_KEY` 區分，因此舊 key 8 筆不視為自然鍵重複。隔離驗收須明示同年度同校碼將同時存在兩組 key；本次正式庫仍只讀、不執行新增。報表 view 內層依 raw key 連 `SYS_B_UNIVERSITY`，對外 key 再投影 SBRD group key；此差異列於衍生 view 另案限制。

## Gate 2–4 驗收案例候選

下列第 1–5 項以**核定的兩份原件**為起點；第 6 項使用另行建立的**合成異常測資**，不得將原件不存在的異常寫成來源事實。所有預期值均須獨立由原始 Excel 建立，不得反推 Python 平面產物。

1. 兩份原件以獨立 JSON mapping 經共用 Python 產生平面 Excel、轉換報告、manifest；技職兩列前置說明只按 mapping 略過並留原因，高教無此略過。來源 SHA、sheet、14 欄、267 原件列及原格／列號完整對上；原件唯讀。
2. Python 對核定來源不改金額／比率語意：高教 778 個 `無` 原字面、技職 390 個 0 原格保留在平面產物；CLI 再按核定規則形成 389＋195 組 `無/無` raw。技職若有單邊 0，驗其逐格轉換，不作整列成對要求。Excel 浮點尾差只依契約轉成最多兩位百分點字串，不以金額重算比率。
3. CLI 拒絕來源／mapping／sheet／表頭／列區間／manifest 或 hash 不符，JSON 預覽零寫入；錯誤訊息保留來源與原列。
4. 獨立於受驗 Python/mapping 的原件 oracle 對兩來源 1068 職級 raw 的 13 個目標欄逐列核對 JSON 與隔離 SQL，含 `TVEDB/HEDB`、分類、四職級、千分位金額、`無`、比率、固定欄與序號交易規則；正式 schema/參照快照與隔離庫分別標示。
5. 在隔離庫先匯 1068 筆，再保留既存資料整批重匯，預期 0 新增、1068 忽略；另建部分既存案例只補缺職級並回報既存欄值差異。另以正式既存 raw 參照建隔離情境，證明 0007 舊 key 8 筆不抑制現行新 key 8 筆新增，且所有舊列原值不變。
6. 合成異常測資須分別驗：空白、負值、非數字或不合法單邊 `無` 使所屬來源批零寫入，`issues` 指問題原列；未知教師類別、學校參照查無／歧義只跳該原列四職級，其餘有效列寫入。實際 SQL 交易故障須驗完整 rollback、業務序號及既存資料不變，解除故障後重試成功。

所有來源、sentinel、歷史鍵、重匯、錯誤粒度、結果格式、raw 範圍及交易界線均已獲使用者裁定。Gate 2 須建立 mapping、有效 Behavior RED 與 Expected Graph；不得用核定原件全部有效來省略異常案例。
