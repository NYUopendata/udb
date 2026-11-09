# 學17高教與技專共同標準長格式

兩來源原始格式只定義在 `config/student-assistant-components.headers.json`。共用 Python `declared-columns-v1` 按宣告展列，CLI 只接受共同七欄：學年度、學校代碼、學校名稱、助理類型、人數、來源列號、來源欄號。原 14／20 欄 CLI profile 已移除。既有總數相容入口僅接受第一列標準平面表頭，不再搜尋原件標題區塊。

| 來源 | Python 結構對應 | CLI 人數政策 | 本批形狀 |
|---|---|---|---|
| 技專 `(X)學17` | 2 個獎助欄標 AWARD、6 個勞僱欄標 LABOR | 無效整數拒絕 | 72 原列 → 576 標準列 → 144 目標列 |
| 高教 `(X)校19` | 1 個獎助欄標 AWARD、2 個勞僱欄標 LABOR | 已授權 TryParse 失敗補 0 並留警告 | 196 原列 → 588 標準列 → 138 目標列 |

技專加總公式已有 Legacy 證據：`report_validation/verify_column/column_sum_hedb/student/student17.py` 第 19–27、53–60 行；第 93、97 行標示技專。保費、分類、說明等未選取欄仍完整保存在原列 ledger，沒有先加總或補零。缺少實體儲存格與空字串仍展列；資料區公式、布林、錯誤型別及合併儲存格明確拒絕。

## 執行

```sh
python3 src/cli/tools/excel/normalize_excel.py \
  --source '<原件.xlsx>' \
  --config src/cli/config/student-assistant-components.headers.json \
  --mapping-id student-assistant-tvedb-long-v1 \
  --out '<新正規化資料夾>' --require-input-contract

IPWeb.ReportImport.Cli student-moe-part-time-student-assistant import \
  --file '<標準長格式.xlsx>' --sheet '(X)學17' \
  --source-profile components-long-v1 --data-source TVEDB \
  --manifest '<manifest.json>' --university-lookup dapper \
  --target json --output '<預覽.json>'
```

高教只替換 mapping ID 為 `student-assistant-hedb-long-v1`、工作表為 `(X)校19`、資料來源為 `HEDB`；CLI profile 相同。數值政策由明示資料來源決定，格式解析不依來源切換。業務處理按年度與校碼群組，檢查負數後做 checked Int32 合計。支援既有英數校碼，群組保留所有去重原始列號。

## 追溯及信任邊界

manifest 記錄原件及產物 SHA256、動態 identity／value 欄對應、標籤、每個標準列的原列／原欄，以及完整原列。CLI 核對全部原始值、標準值、分類標籤及展列覆蓋，拒絕缺漏、重複、座標錯置與更新產物 hash 後的改值。這是依 manifest 動態座標核對來源證明，不是原件版型解析；原表頭語意與宣告正確性由審核過的 JSON mapping 負責。manifest 不是簽章或授權憑證，不能防止對原件、mapping 與全部證據的協同修改。

`SourceRowCount` 為標準列數，`OriginalSourceRowCount` 為原件列數。所有可定位錯誤或補零警告預設輸出 `.errors.json`，每原列一次，保留全部原值、原始表頭、原欄與標準列座標。參照或 Commit 失敗仍保留先前警告；零診斷不產生空檔。ReadSource 的來源證明失敗屬批次拒絕，不將未證實資料當作可信錯誤原列。

## 驗證及限制

契約：`docs/contracts/student-assistant-components-20261103.yaml` v2。有效 RED 包含 .NET build／discovery 成功、24 個行為 assertion 失敗與 1 個總數控制通過，以及 Python 5 個行為 assertion 失敗；主 agent 審查後才實作。新／舊 generic unpivot、學生 config／manifest JSON Schema、完整原列、負數／溢位、trace 防竄改、晚期失敗診斷及舊平面總數均納入回歸。

精確執行、TRX、逐案結果、原件獨立 oracle、隔離 SQL 與正式唯讀核對在本機 `學17標準格式邊界修正/` 證據目錄；程式驗證以 `程式驗證/completion-receipt.json` 為準。七階段與 SQL gateway 未變，仍為新增交易契約。本次修正時正式高教 138 筆、技專 144 筆均已存在，禁止重寫；本次正式庫只讀。未 commit、push 或發布，不延伸宣稱其他表已驗收。
