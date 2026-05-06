# OpenData Release Lifecycle Architecture

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-05
- Owner: OpenData architecture
- Scope: Cross-domain lifecycle for imported OpenData reports, validation, review, release control, and public read-only publication.

## 1. 目標

建立完整的 OpenData 生命週期模型，讓系統可以清楚表示：

- 資料單位何時提交資料。
- pipeline 何時匯入 raw data。
- 哪一次匯入產生哪一版資料。
- 錯誤修正往返是否保留歷史。
- 內部人員與校方人員稽核的是哪一版資料。
- 哪一版資料被納入發布候選。
- 哪一個特定日期對外發布哪一版 read-only material table。
- 同一份 business key 資料不會因重複匯入而在公開資料出現兩筆。

核心原則：

```text
匯入成功 != 稽核通過
稽核通過 != 對外發布
ReleasePublished 才能建立外部 read-only material table
raw 可以保留多次匯入歷史，但同一 release 的 public material table 不可有重複 business key
```

## 2. 架構判定

使用者描述的方向正確：

- raw data table 應是中介資料層，不應直接作為外部讀取來源。
- SQL view 不應是正式外部發布 SSOT；它可以是相容層或內部查詢輔助。
- 外部使用者應讀取已發布的 material table。
- raw data table 需要能識別匯入批次與資料版本。
- 需要新增 lifecycle tables 來串接表冊定義、匯入、檢核、稽核、發布。

需要修正與補充：

- 現況不只是三個 domain。除了 data pipeline、表冊基本資料、稽核功能，還有作業期數、負責人/維護人、legacy workflow state 與對外發布投影。
- 新增的 domain 不應稱為「第三個 domain」。若 `SWIP_ENTITY` 併入稽核功能，它是第四個補強 domain；若 SWIP 獨立建模，它是第五個補強邊界。本文採後者，把 `OpenData Release Lifecycle` 作為跨域版本與發布 SSOT。
- `ACTIVE` / `SERIAL_KEY` 只能表達 legacy row revision 或有效狀態，不能承擔發布版本語意。

## 3. 重複匯入根因與設計修正

已知根因情境：

- 2025-12-06 曾經匯入同年度資料。
- 本次重新匯入財務表冊時，部分表冊同一 business key 已存在。
- 若系統只依 `ACTIVE`, `SERIAL_KEY`, `TRX_DATE` 或 raw table 最新資料推論目前資料，就可能讓舊匯入與新匯入同時被 view 或外部查詢讀到。
- 問題根因不是單純缺少刪除或 update，而是缺少可審核的資料身份、版本取代決策與發布唯一性 gate。

財 2-1、財 2-2、財 2-3 的初始 business key 應至少包含：

```text
YEAR + YEAR_TYPE + DATA_SOURCE + UNIVERSITY_KEY
```

設計修正：

- `ReportDefinitionVersion` 必須宣告該表冊版本的 business key definition。
- raw row 與 dataset row 必須保存 `BUSINESS_KEY_HASH`，讓同一筆業務資料可跨批次比對。
- `DatasetVersionCreated` 後必須執行 duplicate detection，判斷新資料是誤重複、修正版，或允許多列的業務情境。
- 修正版必須明確讓舊 dataset version 轉為 `Superseded`，誤重複必須停在 `DuplicateRejected` 或 `Rejected`，不得進入 review/release。
- `ReleasePublished` 前必須通過 release uniqueness gate，保證同一 `RELEASE_KEY + REPORT_DEFINITION_VERSION_KEY + BUSINESS_KEY_HASH` 最多只有一筆 material row。

這個修正允許 raw table 保留 2025-12-06 與本次匯入歷史，但外部 read-only material table 只能發布經過版本取代或重複排除後的單一結果。

## 4. 現有 Domain 邊界

| Domain | 代表資料表/程式 | 現有責任 | 缺口 |
| --- | --- | --- | --- |
| Data Pipeline | ImportExcel, raw data tables, accounting CLI pipeline | 匯入、轉置、寫入 raw table | 沒有穩定資料版本、發布批次、資料列版本識別。 |
| Report Metadata | `SBR_REPORT_DISPLAY`, `SBR_REPORT_DISPLAY_FORM`, `SBR_REPORT_DISPLAY_CONTACT`, `SBR_REPORT_OPERATOR`, `SYS_B_PERIOD` | 表冊名稱、表頭、期數、聯絡窗口、維護人/負責人、顯示設定 | 表冊定義版本未成為可被資料版本與發布版本引用的 SSOT。 |
| QA / Audit | `QA_OPENDATA_STAT_AUDIT_FORM`, `QA_OPENDATA_STAT_AUDIT_RESULT`, `QA_OPENDATA_STAT_AUDIT_SIGNATURE`, `QA_OPENDATA_STAT_AUDIT_NOTIFY`, `SBR_IMPORT_ERROR` | 檢核表單、錯誤訊息、簽核、通知、匯入錯誤 | 稽核結果沒有明確綁定 dataset version。 |
| Legacy Workflow | `SWIP_ENTITY` | legacy 流程狀態，例如 QC / Finish | 狀態與 OpenData dataset/release lifecycle 沒有穩定橋接。 |
| Release Lifecycle | 新增 `OPENDATA_*` tables | 串接收件、匯入、資料版本、review、release、material publication | 目前不存在。 |

## 5. 新增 Domain：OpenData Release Lifecycle

`OpenData Release Lifecycle` 不取代既有 domain，而是提供跨 domain 的版本與發布 SSOT。

它負責：

- 管理 collection cycle。
- 管理 report definition version。
- 管理 report business key definition 與 duplicate policy。
- 管理 import batch。
- 管理 dataset version。
- 管理 duplicate detection、dataset supersede/reject 決策。
- 管理 review task 與 legacy QA/SWIP bridge。
- 管理 release candidate、scheduled release、published release。
- 管理 release uniqueness gate。
- 管理外部 read-only material table registry。
- 記錄 append-only domain events。

它不負責：

- 解釋每張表冊的業務欄位。
- 取代既有 ImportExcel / CLI pipeline 的 row parsing。
- 取代既有 QA 畫面的所有 UI 行為。
- 直接讓外部讀 raw data table。

## 6. 正式資料流

```text
SBR/SYS metadata
  -> ReportDefinitionVersion
  -> ReportBusinessKeyDefinition
  -> CollectionCycle
  -> RawDataSubmitted
  -> ImportBatch
  -> Raw data table rows
  -> DatasetVersion + DatasetVersionRows
  -> DuplicateDetection
  -> Validation / QA / SWIP review
  -> Approved DatasetVersion
  -> ReleaseCandidate
  -> ReleaseUniquenessGate
  -> Published Release
  -> Public read-only material table
```

## 7. 文件索引

- `review-assessment.md`：System Architecture / PO / QA 審視結論。
- `event-storming.md`：完整 event storming。
- `state-model.md`：生命週期狀態與轉移。
- `schema-design.md`：原表欄位變更、新增表、DDL 草案。
- `migration-options.md`：相容補強方案與完整破壞性目標方案。
- `accounting-cli-pilot-memo.md`：以會計 CLI migration 表冊落地驗證生命週期模型的第一輪備忘。
