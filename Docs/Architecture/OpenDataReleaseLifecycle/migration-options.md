# OpenData Release Lifecycle Migration Options

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-04
- Scope: Compatibility path and full target path for release lifecycle migration.

## 1. Option A - 相容補強方案

目標：

- 不大改 legacy UI 與既有 import 程式。
- raw data table 增加 nullable lifecycle 欄位。
- 新增 lifecycle tables 作為版本與發布 SSOT。
- 既有 SQL view 暫時保留。
- 新 material table 與 legacy view 並行驗證。

變更：

- raw data table 新增 `IMPORT_BATCH_KEY`, `DATASET_VERSION_KEY`, `REPORT_DEFINITION_VERSION_KEY`, `RAW_ROW_ORDINAL`, `SOURCE_ROW_HASH`。
- `SBR_REPORT_DISPLAY_FORM` 新增 `REPORT_DEFINITION_VERSION_KEY`。
- QA / SWIP / import error tables 新增 nullable bridge keys。
- import pipeline 完成後寫入 `OPENDATA_IMPORT_BATCH`, `OPENDATA_DATASET_VERSION`, `OPENDATA_DATASET_VERSION_ROW`。
- release publisher 建立 material table，但 legacy view 可暫時不切換。

優點：

- legacy 變更小。
- 可逐表冊導入。
- 可用 material table 與既有 view 做 parallel compare。

限制：

- legacy view 仍可能被誤用為公開來源。
- QA 畫面若未改查 version context，仍可能只看 legacy current state。
- nullable 欄位在過渡期需要 completeness audit。

完成條件：

- 新匯入資料全部有 import batch 與 dataset version。
- review task 能對應 QA / SWIP legacy rows。
- 至少一張表冊可由 release publisher 建立 material table。
- material table 與既有 view 的公開欄位可比對。

## 2. Option B - 完整破壞性目標方案

目標：

- 外部 read-only 來源完全改成 material table。
- raw data table 不再承擔公開資料語意。
- QA / SWIP / release 全部 version-aware。
- `ACTIVE` 僅保留 legacy row state，不再推論 release state。

破壞性變更：

- raw data table lifecycle 欄位改為 required。
- import pipeline 必須先建立 import batch / dataset version，才能寫 raw rows。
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
- 所有 release 都能回溯到 dataset version 與 report definition version。
- legacy view 不再直接暴露 raw table current state。

## 3. 推薦落地順序

1. 建立 lifecycle tables 與 raw table nullable 欄位。
2. 選一張低風險表冊做 import batch + dataset version ledger。
3. 將 `SBR_REPORT_DISPLAY_FORM.VERSION` 投影成 `OPENDATA_REPORT_DEFINITION_VERSION`。
4. 讓 QA / SWIP review task 以 bridge 方式綁定 dataset version。
5. 建立該表冊的 material table 與 release publisher。
6. 以 material table 對 legacy SQL view 做 row count、hash、欄位值比對。
7. 達成穩定後，將該表冊外部讀取切到 material table 或 compatibility view。
8. 擴展到其他表冊。
9. 所有表冊完成後，將 nullable lifecycle 欄位升級為 required。
10. 下線或改寫直接讀 raw table 的公開 SQL views。

## 4. 不建議的作法

- 只用 `ACTIVE='Y'` 表示目前發布版本。
- 只用 serial key 推論資料版本。
- 讓 SQL view 直接讀 raw table 並當外部發布來源。
- QA 結果只綁表冊與學校，不綁 dataset version。
- 修正資料直接覆蓋舊 raw rows。
