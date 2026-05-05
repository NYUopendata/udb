# OpenData Release Lifecycle State Model

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-05
- Scope: Canonical lifecycle states and transitions.

## 1. CollectionCycle

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Draft | 週期已建立但尚未開放。 | Open, Cancelled |
| Open | 資料單位可提交資料。 | Locked, Closed |
| Locked | 不再接受一般提交，只允許管理者處理例外。 | Closed, Open |
| Closed | 收件週期結束，仍可審核既有 dataset versions。 | Archived |
| Archived | 週期歸檔。 | - |
| Cancelled | 週期取消。 | - |

## 2. ReportDefinitionVersion

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Draft | 表冊定義草稿。 | Active, Cancelled |
| Active | 可被 import batch 與 dataset version 使用。 | Deprecated, Retired |
| Deprecated | 不再給新匯入使用，但歷史版本可重現。 | Retired |
| Retired | 停用。 | - |
| Cancelled | 草稿取消。 | - |

## 3. ImportBatch

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Received | 已收到檔案或資料來源。 | Running, Cancelled |
| Running | pipeline 執行中。 | Succeeded, Failed |
| Succeeded | raw data 已寫入，準備建立 dataset version。 | Versioned |
| Failed | pipeline 失敗。 | Received, Cancelled |
| Versioned | 已建立 dataset version。 | Superseded |
| Superseded | 被修正版取代。 | - |
| Cancelled | 批次取消。 | - |

## 4. DatasetVersion

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Imported | 已由 import batch 建立。 | DuplicateDetected, ValidationFailed, Validated |
| DuplicateDetected | business key 與既有 dataset version 發生衝突，等待重複處理決策。 | DuplicateRejected, Superseding, Rejected |
| DuplicateRejected | 判定為誤重複匯入，不得進入 review 或 release。 | - |
| Superseding | 判定為修正版，將取代指定的前一個 dataset version。 | ValidationFailed, Validated |
| ValidationFailed | 自動檢核失敗。 | CorrectionRequested, Rejected |
| CorrectionRequested | 已要求資料單位修正。 | Superseded, Rejected |
| Validated | 自動檢核通過。 | InternalReview |
| InternalReview | 內部稽核中。 | InternalApproved, Rejected, CorrectionRequested |
| InternalApproved | 內部稽核通過。 | SchoolReview |
| SchoolReview | 校方稽核中。 | SchoolApproved, Rejected, CorrectionRequested |
| SchoolApproved | 校方稽核通過。 | ApprovedForRelease |
| ApprovedForRelease | 可被 release candidate 採用。 | ReleaseCandidate, Superseded |
| ReleaseCandidate | 已納入發布候選。 | Published, Superseded |
| Published | 已被正式發布。 | Superseded |
| Rejected | 被退回且不再修正。 | - |
| Superseded | 被新版取代。 | - |

## 5. ReviewTask

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Pending | 任務已建立但尚未處理。 | InProgress, Cancelled |
| InProgress | 審核中。 | Approved, Rejected, Returned |
| Returned | 要求資料單位或 pipeline 修正。 | InProgress, Cancelled |
| Approved | 該 review task 通過。 | - |
| Rejected | 該 review task 不通過。 | - |
| Cancelled | 任務取消。 | - |

Review task types:

- `InternalDataReview`
- `SchoolDataReview`
- `SignatureFileReview`
- `ImportErrorReview`
- `ReleaseReadinessReview`

## 6. Release

| State | Meaning | Allowed next states |
| --- | --- | --- |
| Draft | 發布批次草稿。 | Candidate, Cancelled |
| Candidate | 發布項目已凍結，可進行發布前檢查。 | Scheduled, Draft, Cancelled |
| Scheduled | 已排程發布日期。 | Publishing, Cancelled |
| Publishing | material table 建置中。 | Published, Failed |
| Published | 已對外發布。 | Superseded, RolledBack |
| Failed | 發布失敗，沒有完成切換。 | Scheduled, Cancelled |
| RolledBack | 已回復至前一發布版本。 | - |
| Superseded | 被新 release 取代。 | - |
| Cancelled | 發布取消。 | - |

## 7. PublicationMaterial

| State | Meaning | Allowed next states |
| --- | --- | --- |
| BuildPending | 等待 materialization。 | Building, Cancelled |
| Building | 正在轉置/寫入 material table。 | Ready, Failed |
| Ready | 建置完成，等待 release 切換。 | Published, Failed |
| Published | 外部 read-only 查詢來源。 | Superseded, RolledBack |
| Failed | 建置失敗。 | BuildPending, Cancelled |
| Superseded | 被新 material version 取代。 | - |
| RolledBack | 發布回復後不再是目前外部版本。 | - |
| Cancelled | 建置取消。 | - |

## 8. 不變條件

- `Published` release 的 item list 不可就地修改。
- `Published` material rows 不可由 import pipeline 直接更新。
- raw data table 的 `ACTIVE` 不代表外部發布狀態。
- QA / SWIP 狀態必須能追溯到 dataset version。
- 修正資料必須建立新的 dataset version，不得覆蓋舊版。
- dataset version 進入 review 前，必須完成 business key 重複檢查。
- `DuplicateDetected` 不得直接進入 review、release candidate 或 published。
- 若 duplicate policy 是 `RejectDuplicate`，重複 dataset version 必須停在 `DuplicateRejected` 或 `Rejected`。
- 若 duplicate policy 是 `SupersedePrevious`，新 dataset version 必須記錄被取代的前一版，前一版必須在發布前轉為 `Superseded`。
- public material table 同一 `RELEASE_KEY + REPORT_DEFINITION_VERSION_KEY + BUSINESS_KEY_HASH` 最多只能有一筆資料；除非該 report business key definition 明確標示 `AllowMultipleRows`。
