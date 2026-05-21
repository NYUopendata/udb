# OpenData Release Lifecycle Accounting CLI Pilot Memo

Document metadata:
- Version: 0.1.0
- Status: memo
- Last updated: 2026-05-05
- Scope: Minimum landing experiment for applying `OpenData Release Lifecycle` to migrated accounting CLI reports.

## 1. 目的

本備忘記錄 `OpenData Release Lifecycle` 第一輪落地實驗範圍。

本輪目標不是完整改造 legacy UI、QA/SWIP 或所有外部查詢，而是先用已完成 CLI migration 的會計表冊驗證相容補強路徑：

- raw data table 可以保留多次匯入歷史。
- dataset version 可以辨識同一筆業務資料。
- duplicate detection 可以在 review/release 前阻擋未決重複。
- release publisher / material table 可以保證同一 release 不發布重複 business key。

## 2. 實驗表冊

第一輪使用 `W1` 三張已完成 CLI migration 與 acceptance 的表冊：

| Sheet | CLI config | Target table | 狀態 |
| --- | --- | --- | --- |
| 財2-1 | `accounting-cash-flows-statement` | `ACCOUNTING_CASH_FLOWS_STATEMENT` | `CLI_DONE` |
| 財2-2 | `accounting-tuitions-fees-income` | `ACCOUNTING_TUITIONS_FEES_INCOME` | `CLI_DONE` |
| 財2-3 | `accounting-balance-sheet` | `ACCOUNTING_BALANCE_SHEET` | `CLI_DONE` |

選擇理由：

- 三張表冊已在 `src/cli/docs/shared-workbook-normalization/migration-checklist.yaml` 標記完成 CLI migration。
- `migration-options.md` 已指定財 2-1、財 2-2、財 2-3 作為 2025-12-06 重複匯入根因驗證的第一批。
- 三張表冊的初始 business key 可先共用同一組欄位。

## 3. 第一階段 Business Key

第一階段使用文件已定義的 business key：

```text
YEAR + YEAR_TYPE + DATA_SOURCE + UNIVERSITY_KEY
```

用途：

- 計算 raw row / dataset row 的 `BUSINESS_KEY_HASH`。
- 比對同 collection cycle / report definition version 下不同 dataset versions 是否代表同一筆業務資料。
- 作為 release uniqueness gate 與 public material table unique index 的基準。

## 4. 建議落地順序

1. 補三張表冊的 contract lifecycle section。
2. 在 Docker MSSQL 實驗 lifecycle tables 與 nullable raw table lifecycle 欄位。
3. 先用 post-commit lifecycle projection 建立 `OPENDATA_IMPORT_BATCH`、`OPENDATA_DATASET_VERSION`、`OPENDATA_DATASET_VERSION_ROW`。
4. 計算 `SOURCE_ROW_HASH` 與 `BUSINESS_KEY_HASH`。
5. 對 2025-12-06 舊匯入與本次重匯資料產生 duplicate report。
6. 先以 `RejectDuplicate` 驗證未決重複不得進入 release candidate。
7. 建立單表冊 material table prototype。
8. 比對 material table 與既有 legacy SQL view 的 row count、欄位值與 hash。
9. 驗證同一 release / report definition / business key 不會寫出兩筆 material rows。

## 5. 第一階段不納入範圍

- QA / SWIP UI 全面 version-aware 改造。
- 所有會計表冊一次導入 lifecycle。
- nullable lifecycle 欄位升級為 required。
- legacy SQL view 對外讀取切換。
- rollback UI 與完整 post-publication correction 流程。
- 直接改 production schema。

## 6. 需要拍板的設計點

### 6.1 Duplicate Policy

第一輪建議先採：

```text
RejectDuplicate
```

原因：

- 最小化 PO 決策複雜度。
- 先驗證重複匯入防線是否能阻擋錯誤發布。
- 後續再增加 `SupersedePrevious` 修正版流程。

### 6.2 Lifecycle Key 寫入時機

第一輪建議先採：

```text
post-commit lifecycle projection
```

原因：

- 不先破壞既有 CLI import equivalence。
- 可在 commit 成功後建立 dataset version ledger。
- raw table lifecycle 欄位保持 nullable，符合 Option A 相容補強策略。

第二輪再評估是否將 lifecycle context 提前到 `PrepareWrite`，讓 raw rows 在寫入當下就帶 `IMPORT_BATCH_KEY`、`DATASET_VERSION_KEY` 與 `REPORT_DEFINITION_VERSION_KEY`。

## 7. Acceptance

第一輪完成條件：

- 三張表冊 contract 已宣告 lifecycle 實驗欄位、business key 與 duplicate policy。
- Docker MSSQL 可建立 lifecycle tables 與必要 nullable 欄位。
- 一次 CLI import 成功後可建立 import batch 與 dataset version ledger。
- 同 business key 再匯入時會產生 duplicate report。
- 未處理 duplicate 的 dataset version 不得進入 release candidate。
- public material table 同一 release / report definition / business key 最多一筆。
- material table 與 legacy SQL view 可產生比對報告。

## 8. 關聯文件

- `Docs/Architecture/OpenDataReleaseLifecycle/README.md`
- `Docs/Architecture/OpenDataReleaseLifecycle/migration-options.md`
- `Docs/Architecture/OpenDataReleaseLifecycle/schema-design.md`
- `Docs/Architecture/OpenDataReleaseLifecycle/state-model.md`
- `src/cli/docs/shared-workbook-normalization/migration-sop.md`
- `src/cli/docs/shared-workbook-normalization/migration-checklist.yaml`
