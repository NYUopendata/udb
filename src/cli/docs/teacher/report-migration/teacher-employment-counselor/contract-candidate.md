# 教8 專、兼任輔導人員數 raw 匯入契約候選

狀態：**Gate 1 LOCKED（主 agent 已審查並核准原值表示與 SQL 輸出界線修訂）**。來源及年度、raw-only、同鍵忽略並補缺列、逐列 process result JSON、指定異常逐列拒絕均由使用者核定；雙來源單交易、結構／hash／參照前置整批拒絕、來源內碰撞整批拒絕、SQL rollback 結果則由主 agent 審查為本批設計推導。共通程序依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)；原件版本差異、既有匯入行為與正式 schema 唯讀查證見 [來源盤點](source-assessment.md)。不把舊 WinForms 的靜默轉零或繼續寫入當作新行為。

## 使用者已核定範圍與政策

- 來源為 `local-imports/11410/資訊公開/技專/第三次/教職類/113技專專、兼任輔導人員數.xlsx` 的 `工作表1`（SHA-256 `b5e84d776b92e1a3d877d494daec9e0e5ea493ece8adc37b486f36ff8b2306f6`，584 資料列）及 `local-imports/11410/資訊公開/高教/第三次/教職類/113-高教專、兼任輔導人員數.xlsx` 的 `工作表2`（SHA-256 `eee6aa1b04d2bc9e6cb583115d932fd094b819fb945f37c62a7b212d36988ae8`，450 資料列）。`11410` 是交付批次；資料為 **113 學年度**、上／下兩學期。本批只完成兩來源 raw 表 `dbo.SIRD_EMPLOYMENT_COUNSELOR` 的匯入，既有衍生 `OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW` 另案。
- 已存在正式自然鍵 `(DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,SERVICE_KIND,HAVE_LICENSE)` 的列要**忽略、不更新既存值**；部分既存時只補入缺少的列。重匯透過 CLI JSON process result **逐來源列**輸出完整原值、原列號、寫入／忽略狀態與中文 `錯誤原因` 欄位；不需 CSV。
- 空白或未知 `專兼任`、空白或未知 `是否具有專業證照`，以及 `輔導人員數` 或 `就業輔導人員數` 缺值、非整數或負數時，**逐來源列拒絕並跳過**，process result 保留完整原列及原因；同批其他有效列繼續匯入。上述異常不以 0 替代，也不悄悄補行。原件第三次兩來源目前沒有這些異常。

## 來源至 raw 的映射

每來源各有一份 JSON mapping，精確指定 sheet、單層八欄表頭、第 2 列起資料範圍、輸出表頭、來源列號與原值追溯。共用 Python 即使處理已平面的原件仍產生約定平面 XLSX、轉換報告與來源／mapping／產物雜湊 manifest；只做結構整理，不在 Python 把人數缺值變成 0、不補高教缺少的分類組合。共用 Python 按既有介面以**文字字面**寫入平面產物；高教原件兩人數欄 450×2＝900 個數字儲存格轉為文字格，字面數值必須逐格零差。這是已知格式表示差異，`allowedTransforms` 仍為 `[]`，不新增虛構轉換。CLI 只接收兩份 mapping 所產生的約定格式，不讀原始 Excel 表頭變種。

| 原件欄位 | raw 欄位或用途 |
| --- | --- |
| 學年度 | 僅允許核定的 `113`；經 `SYS_RPT_MST` 與學期查 `RPT_MST_KEY` |
| 學期 | 技專 `上/下→1/2`；高教原值 `1/2`；兩來源各自參照 `SYS_RPT_MST` |
| 學校代碼 | 用來源主檔 `SYS_B_UNIVERSITY` 查唯一 `UNIVERSITY_KEY`；原四碼保留供結果追溯 |
| 學校名稱 | 原值保留供追溯，不覆寫主檔名稱 |
| 專兼任 | 技專 `專任/兼任→SERVICE_KIND=Full/Part`；高教 `Full/Part` 保持代碼 |
| 是否具有專業證照 | 技專 `是/否→HAVE_LICENSE=Y/N`；高教 `Y/N` 保持代碼 |
| 輔導人員數 | `COUNSELOR int`，包含來源零值 |
| 就業輔導人員數 | `EMPLOYMENT_COUNSELOR int`，包含來源零值 |

兩來源每原件列各對應**一筆** raw；有效原列預期上限 584＋450＝1,034 筆。高教每校每學期只有 1 至 4 種專兼任×證照組合，未提供的組合不插入任何列，也不推定為零。來源原值與儲存型別須可查：技專兩人數在 Excel 中為文字，高教為數字；CLI 都必須精確解析成 `int`，非整數／溢位按核定的逐列拒絕政策處理。

沿用舊 importer 的 raw 表示：`DATA_SOURCE=TVEDB/HEDB`、`EMPLOYMENT_COUNSELOR_SERIAL_KEY=1`、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`；`TRX_DATE` 取交易時間，`EMPLOYMENT_COUNSELOR_KEY` 從 `SEQ_RPT` 配號，`RPT_SEQ` 由資料庫 identity 配號。正式 `RPT_SEQ` clustered PK 及上述唯一索引均已唯讀核對；兩個人數欄雖 nullable，本契約的有效列只寫非負整數。`ACTIVE=N` 是 raw 待發布狀態，本批不執行發布 SQL。

## Process result JSON 候選

CLI `--target json` 只產預覽，不寫資料庫，且不得把預覽標成已寫入；`--target mssql` 在交易結果確定後輸出實際狀態。逐原列清單須按來源及原列號穩定排序，每列包含：

```json
{
  "source": "TVEDB",
  "sourceFileSha256": "<原件 SHA-256>",
  "sourceSheet": "工作表1",
  "sourceRowNumber": 2,
  "originalValues": {
    "學年度": "113",
    "學期": "上",
    "學校代碼": "0022",
    "學校名稱": "國立臺灣科技大學",
    "專兼任": "專任",
    "是否具有專業證照": "是",
    "輔導人員數": "6",
    "就業輔導人員數": "2"
  },
  "status": "written",
  "錯誤原因": ""
}
```

`originalValues` 的八格一律為**來源格字面文字**的 JSON string；空白格為空字串，文字前後空白不得 trim。高教原件的數字儲存格例如 0、11，因共用 Python 的格式表示，輸出為字串 `"0"`、`"11"`；process result 不宣稱保留 Excel cell 儲存型別。獨立原件測試須逐格比對字面、空白及原列號，並單獨揭露高教 900 格數字轉文字的已核准表示差異。CLI 再將兩人數欄精確解析為 `int`。這項 Gate 1 修訂由主 agent 在前處理實測發現型別轉換後核准，未改使用者要求的原值追溯語意。固定 `status` 候選：`ready`（JSON 預覽中的有效列，未寫庫）、`written`（SQL 成功新增）、`ignored`（同鍵已存在，既存值保留）、`rejected`（分類或人數無效而逐列跳過）、`rolled_back`（原擬寫入但 SQL 故障導致交易回滾）。`ignored` 的 `錯誤原因` 為「自然鍵已存在，忽略」；既存兩人數與原件不同時追加具體欄位差異及「保留既存值」，不修改正式列。`rejected` 的 `錯誤原因` 指出欄名、原值與驗證原因。`written`／`ready` 的原因為空字串；`rolled_back` 包含交易故障原因。

若來源結構、原件／mapping／manifest／平面產物雜湊或參照在交易前驗證失敗，CLI 以非零 exit 回傳**批次錯誤**、來源識別及可取得的原列號，零寫入；此時沒有可信的逐列成功結果，不輸出含 `written`／`rolled_back` 的 process result。若 SQL 交易已開始且發生故障，CLI 完整回滾後仍須以 **stdout 回傳 process result** 並以非零 exit 結束：本次待新增的有效列標 `rolled_back`，逐列資料異常仍標 `rejected`，已存在且未改動的列可標 `ignored`，總計反映零成功新增，`transactionStatus=rolled_back`。不得以非零 exit 代替可核對的逐列回滾結果。

JSON 頂層候選至少有 `sources`、`rows`、`totals`、`transactionStatus`。`totals` 按來源與總計列出原列數、`ready`、`written`、`ignored`、`rejected`、`rolled_back` 筆數；每筆可解析原列恰有一個狀態，總數必須守恆。JSON 輸出不得洩漏連線憑證。`--target mssql` 的 process result **只輸出 stdout**，不得同時指定 `--output`，避免已提交資料後因檔案建立失敗而丟失結果；`--output <new.json>` 僅供 `--target json` 預覽，若指定須與 stdout 同一筆結果。此修訂由主 agent 在 fill 審查時核准，未改使用者要求的 JSON 逐列結果。

## 主 agent 已審查的設計推導

- **兩來源一批單交易**：一次命令需同時接收兩份平面 XLSX 及各自 manifest。兩來源皆完成結構／hash 與參照驗證後才進處理；有效列合併在一個 SQL 交易。任一 SQL 步驟失敗，本批新列全部回滾、既存資料不變，process result 的待寫列標 `rolled_back` 且 CLI 非零 exit，可修正後重試。逐列拒絕的來源資料異常只影響該列，不能讓另一有效列被默默略過。
- **結構錯誤整批拒絕**：來源 SHA、mapping、manifest、平面產物雜湊或欄序不符，來源 sheet／年度不符、資料列追溯缺失時，整批拒絕且零資料庫寫入；不回退去解析原始來源。學期非 `上/下` 或 `1/2` 亦列為來源範圍錯誤，建議整批拒絕。
- **主檔參照錯誤整批拒絕**：學校依 `SYS_B_UNIVERSITY` 的來源身分規則 `ACTIVE=Y`、`IS_OLD!='Y'` 查唯一 key，不用 SBRD `CURRENT` 顯示狀態篩除。缺校或有效多候選、期間鍵缺失時建議整批拒絕並報原列號；這是防止錯誤寫入的設計建議，並非使用者已裁定的逐列異常範圍。
- **來源內碰撞整批拒絕**：兩個不同原列若映射到相同正式自然鍵，建議在寫入前拒絕整批並報兩個原列號，不把第二列當成「正式庫既存」忽略；來源內重複與正式庫既存是不同情況。來源目前無碰撞，核對後若不同校碼解析到同一 `UNIVERSITY_KEY` 亦應檢查。
- **零與缺組合**：零值是有效原列；高教缺少的組合不產生 raw 列。這是忠於原件的映射推導，不將校／學期行數補成技專的四列。

## 七階段責任與驗收

| 階段 | 本表冊職責 |
| --- | --- |
| `ReadSource` | 唯讀接收兩份約定平面 XLSX、各自 manifest 與 mapping 身分 |
| `Validate` | 驗 SHA、sheet、八欄、年度、來源列號、產物完整性；結構錯誤整批停止 |
| `ApplyBusinessRules` | 逐列驗分類及人數；無效列標 `rejected`，保留完整原值和原因；有效列映射學期／代碼 |
| `ShapeTarget` | 每有效原列產一筆 raw 模型、保留來源行追溯與待處理狀態 |
| `PrepareWrite` | 唯讀取得期間與學校唯一 key，查來源內鍵碰撞，預備 JSON 結果與待寫計畫 |
| `Commit` | 單一交易查正式自然鍵，忽略既存且不更新，只對缺列配 `SEQ_RPT` 並寫入；此階段才可寫庫 |
| `ProjectResult` | 按原列順序輸出含原值、狀態、`錯誤原因` 的 CLI JSON 與來源／總計守恆摘要 |

至少驗：兩份原件各自 mapping 與全列追溯、一次命令雙來源；第二／第三版雖值相同但 hash 不可互換；原件文字／數值型人數、上／下與 1／2、專任／兼任與 Full／Part、是／否與 Y／N、零值及高教缺組合；無效分類／人數逐列 `rejected` 但其他列成功、每列原值及原因完整；錯來源／sheet／欄序／hash／mapping／manifest／年度整批拒絕；缺校、有效多候選、期間缺鍵及來源內碰撞依審定政策拒絕；正式 schema／參照快照與隔離 SQL 分開；原件獨立 oracle 對 Python 平面／CLI JSON／隔離 SQL **1,034 原列逐欄**核對，數量及兩欄合計一致；JSON 預覽零寫入；保留既存資料完整重匯全部 `ignored`，部分既存只新增缺列，數值不同亦不更新並在結果揭露；實際 SQL 故障時兩來源新增全部回滾、既存資料與序號符合交易規則、結果標 `rolled_back`，修正後 retry 可補入。正式資料寫入、發布、其他年度與衍生 view 不在本批通過範圍。
