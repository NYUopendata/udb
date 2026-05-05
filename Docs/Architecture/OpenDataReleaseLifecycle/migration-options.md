# OpenData Release Lifecycle Migration Options

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-05
- Scope: Compatibility path and full target path for release lifecycle migration.

## 1. Option A - 相容補強方案

目標：

- 不大改 legacy UI 與既有 import 程式。
- raw data table 增加 nullable lifecycle 欄位。
- raw data table 增加 nullable business key hash 欄位。
- 新增 lifecycle tables 作為版本與發布 SSOT。
- 新增 report business key definition 與 duplicate detection。
- 既有 SQL view 暫時保留。
- 新 material table 與 legacy view 並行驗證。

變更：

- raw data table 新增 `IMPORT_BATCH_KEY`, `DATASET_VERSION_KEY`, `REPORT_DEFINITION_VERSION_KEY`, `RAW_ROW_ORDINAL`, `SOURCE_ROW_HASH`, `BUSINESS_KEY_HASH`。
- `SBR_REPORT_DISPLAY_FORM` 新增 `REPORT_DEFINITION_VERSION_KEY`。
- 新增 `OPENDATA_REPORT_BUSINESS_KEY_DEFINITION`，宣告各 report definition version 的 business key 與 duplicate policy。
- QA / SWIP / import error tables 新增 nullable bridge keys。
- import pipeline 完成後寫入 `OPENDATA_IMPORT_BATCH`, `OPENDATA_DATASET_VERSION`, `OPENDATA_DATASET_VERSION_ROW`。
- import pipeline 完成後執行 duplicate detection，未決重複不得進入 review。
- release publisher 建立 material table，但 legacy view 可暫時不切換。

優點：

- legacy 變更小。
- 可逐表冊導入。
- 可用 material table 與既有 view 做 parallel compare。

限制：

- legacy view 仍可能被誤用為公開來源。
- QA 畫面若未改查 version context，仍可能只看 legacy current state。
- nullable 欄位在過渡期需要 completeness audit。
- 只要外部仍直接讀 raw-based legacy view，就仍可能看到 2025-12-06 舊匯入與新匯入同時存在的資料。

完成條件：

- 新匯入資料全部有 import batch 與 dataset version。
- 新匯入資料全部有 business key hash。
- 財 2-1、財 2-2、財 2-3 已能偵測 `YEAR + YEAR_TYPE + DATA_SOURCE + UNIVERSITY_KEY` 重複。
- review task 能對應 QA / SWIP legacy rows。
- 至少一張表冊可由 release publisher 建立 material table。
- material table 與既有 view 的公開欄位可比對。
- release publisher 對 material table 寫入前會阻擋同 release business key 重複。

## 2. Option B - 完整破壞性目標方案

目標：

- 外部 read-only 來源完全改成 material table。
- raw data table 不再承擔公開資料語意。
- QA / SWIP / release 全部 version-aware。
- `ACTIVE` 僅保留 legacy row state，不再推論 release state。

破壞性變更：

- raw data table lifecycle 欄位改為 required。
- raw data table business key hash 改為 required，或由 dataset row ledger 強制保存。
- import pipeline 必須先建立 import batch / dataset version，才能寫 raw rows。
- report definition version 必須先有 business key definition，才能開放收件或匯入。
- QA tables 必須綁定 `DATASET_VERSION_KEY` 或 `REVIEW_TASK_KEY`。
- `SWIP_ENTITY` 若參與 OpenData review，必須綁定 lifecycle entity。
- 所有對外查詢改讀 `OPENDATA_PUB_*` material tables。
- 舊 SQL view 改為 compatibility view 或下線。

優點：

- 發布邊界清楚。
- QA 可完整追溯稽核對象。
- rollback 與 post-publication correction 有正式模型。
- 外部查詢與內部 raw state 分離。

成本：

- 需要改既有查詢入口。
- 需要資料回填與雙軌驗證。
- 需要 UI / service layer 調整為 version-aware。

完成條件：

- 所有外部 read-only consumer 已改讀 material table 或 compatibility view。
- 所有新資料版本都有 dataset version。
- 所有新資料版本都有 business key hash 與 duplicate decision。
- 所有 release 都能回溯到 dataset version 與 report definition version。
- 所有 material table 都有 release/report definition/business key 唯一性約束。
- legacy view 不再直接暴露 raw table current state。

## 3. 推薦落地順序

1. 建立 lifecycle tables 與 raw table nullable 欄位。
2. 選一張低風險表冊做 import batch + dataset version ledger。
3. 將 `SBR_REPORT_DISPLAY_FORM.VERSION` 投影成 `OPENDATA_REPORT_DEFINITION_VERSION`。
4. 為該表冊建立 `OPENDATA_REPORT_BUSINESS_KEY_DEFINITION`。
5. 回填既有資料的 business key hash，先針對 2025-12-06 舊匯入與本次重匯資料產生 duplicate report。
6. 讓 QA / SWIP review task 以 bridge 方式綁定 dataset version。
7. 建立該表冊的 material table 與 release publisher。
8. 以 material table 對 legacy SQL view 做 row count、hash、欄位值比對。
9. 達成穩定後，將該表冊外部讀取切到 material table 或 compatibility view。
10. 擴展到其他表冊。
11. 所有表冊完成後，將 nullable lifecycle 欄位升級為 required。
12. 下線或改寫直接讀 raw table 的公開 SQL views。

## 4. 2025-12-06 重複匯入驗證

第一批應使用財 2-1、財 2-2、財 2-3 驗證根因是否被解決：

```text
business key = YEAR + YEAR_TYPE + DATA_SOURCE + UNIVERSITY_KEY
```

驗證項目：

- 對 2025-12-06 舊匯入與本次重匯資料回填 `BUSINESS_KEY_HASH`。
- 匯入後產生 duplicate report，列出同 collection cycle / report definition / business key 的多個 dataset versions。
- 若新資料是誤重複，dataset version 必須停在 `DuplicateRejected` 或 `Rejected`。
- 若新資料是修正版，必須指定 `DUPLICATE_OF_DATASET_VERSION_KEY`，且前一版在發布前轉為 `Superseded`。
- release candidate 若仍有未處理重複，`ReleaseUniquenessGateFailed`，不得發布。
- public material table 同一 release 不得存在兩筆相同 business key。

## 5. 不建議的作法

- 只用 `ACTIVE='Y'` 表示目前發布版本。
- 只用 serial key 推論資料版本。
- 讓 SQL view 直接讀 raw table 並當外部發布來源。
- QA 結果只綁表冊與學校，不綁 dataset version。
- 修正資料直接覆蓋舊 raw rows。
- 重複匯入後用 `TRX_DATE` 或人工 update 決定哪一筆對外有效。
