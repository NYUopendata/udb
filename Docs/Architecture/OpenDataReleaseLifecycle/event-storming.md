# OpenData Release Lifecycle Event Storming

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-04
- Scope: Events, commands, actors, policies, and read models for the OpenData release lifecycle.

## 1. Actors

| Actor | Responsibility |
| --- | --- |
| 資料單位 | 提交 raw data、修正錯誤、確認校方稽核。 |
| Pipeline Operator | 啟動匯入 pipeline、處理技術失敗。 |
| Internal Reviewer | 進行內部檢核、退回或核可資料版本。 |
| School Reviewer | 代表校方確認資料版本。 |
| Release Manager | 建立 release candidate、排程、發布、rollback。 |
| External Consumer | 讀取已發布 read-only material table。 |
| Lifecycle Service | 產生版本、狀態轉移、事件紀錄、發布投影。 |

## 2. Commands And Events

| Command | Event | Aggregate |
| --- | --- | --- |
| OpenCollectionCycle | CollectionCycleOpened | CollectionCycle |
| ActivateReportDefinitionVersion | ReportDefinitionVersionActivated | ReportDefinitionVersion |
| SubmitRawData | RawDataSubmitted | ImportBatch |
| ExecuteImportPipeline | ImportBatchStarted / ImportBatchCompleted / ImportBatchFailed | ImportBatch |
| CreateDatasetVersion | DatasetVersionCreated | DatasetVersion |
| CompleteValidation | DatasetValidationCompleted | DatasetVersion |
| FailValidation | DatasetValidationFailed | DatasetVersion |
| RequestCorrection | CorrectionRequested | DatasetVersion |
| ResubmitCorrectedData | CorrectedDataResubmitted | ImportBatch |
| RequestInternalReview | InternalReviewRequested | ReviewTask |
| ApproveInternalReview | InternalReviewApproved | ReviewTask |
| RejectInternalReview | InternalReviewRejected | ReviewTask |
| RequestSchoolReview | SchoolReviewRequested | ReviewTask |
| ApproveSchoolReview | SchoolReviewApproved | ReviewTask |
| RejectSchoolReview | SchoolReviewRejected | ReviewTask |
| CreateReleaseCandidate | ReleaseCandidateCreated | Release |
| SchedulePublication | PublicationScheduled | Release |
| PublishRelease | ReleasePublished | Release |
| FailPublication | ReleasePublicationFailed | Release |
| RollbackRelease | ReleaseRolledBack | Release |

## 3. Policies

| Policy | Trigger | Action |
| --- | --- | --- |
| Import success creates dataset version | `ImportBatchCompleted` | 建立 `DatasetVersion` 與 `DatasetVersionRow`。 |
| Validation failure blocks review | `DatasetValidationFailed` | 狀態轉為 `ValidationFailed`，可要求修正。 |
| Correction creates a new version | `CorrectedDataResubmitted` | 新增 dataset version，舊版轉為 `Superseded` 或 `Rejected`。 |
| Internal approval gates school review | `InternalReviewApproved` | 建立 school review task。 |
| School approval gates release candidate | `SchoolReviewApproved` | dataset version 可進入 release candidate。 |
| Release candidate freezes item list | `ReleaseCandidateCreated` | release item 不可隨意替換；替換需產生新事件。 |
| Scheduled publication owns public table | `PublicationScheduled` | 到期後 release publisher 建立 material table rows。 |
| Public read model only changes on release | `ReleasePublished` | 外部 read-only material table 才切換版本。 |

## 4. Full Event Flow

```text
CollectionCycleOpened
ReportDefinitionVersionActivated
RawDataSubmitted
ImportBatchStarted
ImportBatchCompleted
DatasetVersionCreated
DatasetValidationCompleted
InternalReviewRequested
InternalReviewApproved
SchoolReviewRequested
SchoolReviewApproved
ReleaseCandidateCreated
PublicationScheduled
ReleasePublished
```

修正往返：

```text
DatasetValidationFailed
CorrectionRequested
CorrectedDataResubmitted
ImportBatchCompleted
DatasetVersionCreated
PreviousDatasetVersionSuperseded
```

發布後修正：

```text
ReleasePublished
PostPublicationIssueReported
CorrectedDataResubmitted
DatasetVersionCreated
ReleaseCandidateCreated
PublicationScheduled
ReleasePublished
PreviousReleaseSuperseded
```

Rollback：

```text
ReleasePublicationFailed
ReleaseRolledBack
PreviousReleaseRestored
```

## 5. Read Models

| Read model | Source | Purpose |
| --- | --- | --- |
| Collection dashboard | CollectionCycle, DatasetVersion, ReviewTask | 追蹤各校/各表冊收件與審核狀態。 |
| Import batch dashboard | ImportBatch, DatasetVersionRow, SBR_IMPORT_ERROR | 追蹤 pipeline 成功/失敗與資料列錯誤。 |
| Review dashboard | ReviewTask, QA tables, SWIP_ENTITY | 給內部與校方稽核使用。 |
| Release dashboard | Release, ReleaseItem, DatasetVersion | 顯示候選、排程、發布與 rollback。 |
| Public read-only table | Material tables | 對外查詢來源。 |
