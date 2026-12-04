# 舊表路徑與原型 25 張表的等價對照（驗收基準）

> 建立：WI-06-0077（2026-11-24）。之後每搬完一項功能，就在同一輪更新本表的狀態與證據欄。
>
> 依據：原型 schema `src/IP.Verification.Infrastructure/Migrations/001`–`018`；舊表路徑 `external/as-is-candidates/verification/local-db/legacy-*.sql`，以及隔離庫 `VerificationLegacyConsolidated` 的實際欄位。

## 1. 判定規則

原型某一項職責要算「等價」，三個條件都要成立：

1. 舊表路徑有對應的儲存位置：既有表、增強欄位，或新表。
2. 經 HTTP 或 repository 呼叫時，對外行為與原型相同：狀態碼、錯誤代碼、重送結果、失效規則。
3. 有一個舊表路徑的測試證明它；測試名稱列在證據欄。
4. 它依賴的資料能由系統本身的功能產生，不是只能靠測試直接寫入資料庫。

**更正（WI-06-0078）**：第 4 條是事後補上的。下面標為「等價」的檢核、回覆、總表、核章各列，都只滿足前三條：它們讀寫的 FORM_UNIVERSITY 檢核列與 `DATA_REVISION`，目前只由測試 fixture 寫入。產生檢核列的整期初始化（`:initialize`）尚未搬，所以這些列在正式環境還跑不起來。初始化搬完並以它產生的資料重跑之後，才算真正等價。

狀態代號：

| 代號 | 意思 |
|---|---|
| **等價** | 三個條件都成立。 |
| **部分** | 有儲存位置，但端點還沒接上，或沒有舊表測試。 |
| **差異** | 已搬，但能力比原型少。列入第 5 節待裁定，或註明已經裁定。 |
| **未搬** | 舊表路徑還沒有對應；在單一路徑下，該端點回 503。 |

「不用 FK、以 UK 加應用程式檢查並 fail closed」是已經裁定的設計。原型的外鍵不另外逐條列為差異；改由各列的 fail closed 測試證明完整性。

## 2. 舊表路徑實際新增的表

舊表路徑一共只新增 4 張表，其餘全部是在既有表加增強欄位：

| 新表 | 承接的原型職責 |
|---|---|
| `QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY` | ReportCheck：每校每表冊一列、回覆版本、目前結果、適用性世代 |
| `QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW` | VerificationStage：期程的開放、截止與提前關閉時間 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT` | SignatureUploadAttempt：上傳前預先寫入、之後不再更動的檔案清單（manifest），以及 requestId 綁定 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG` | 原型 SignatureUploadAttempt 的檔案儲存觀測紀錄 |

## 3. API 端點狀態（37 個）

| 狀態 | 數量 | 端點 |
|---|---|---|
| 等價 | 13 | reportConfigs 的 POST、GET 單筆、PATCH（顯示順序）、:close；reportChecks/{check} 的 GET、:respond、:withdraw；summary GET；signatureSubmissions 的 POST、清單 GET、單筆 GET；attachments 的 GET、DELETE |
| 部分 | 1 | summary:download：已接上舊表總表讀取，但沒有舊表 HTTP 測試 |
| 未搬 | 23 | reportConfigs 清單 GET；stages ×3；schoolVerifications 清單 GET、單筆 GET、:initialize、:changeApplicability；reportChecks 清單 GET、:batchRespond；responses 清單與單筆 GET ×2；operations ×5（批次）；reminders ×3；unlockGrants ×3 |

## 4. 25 張表職責對照

### 4.1 已搬或部分搬的表

| 原型表 | 職責 | 舊表路徑位置 | 狀態 | 證據（舊表測試） |
|---|---|---|---|---|
| SchemaMigration | 版本、腳本雜湊、schema 指紋 | 資料庫 extended property：每項功能一個版本標記，另有整體 schema 指紋 | 等價 | `Service_login_opens_the_marked_consolidated_database`；各輪的 migration-*.log |
| SchoolVerification | 期別與學校的根列、需求版本、列版本 | SIGNATURE（`SECTION=First`）＋`REQUIREMENT_REVISION`、`ROW_VERSION` | 等價 | `Respond_adds_legacy_result_history_and_requirement_in_one_transaction` |
| 〃 | 目前核章的指標（CurrentSignatureEvidenceId） | SIGNATURE.`CURRENT_SUBMISSION_KEY` | 等價 | `Re_upload_at_same_revision_without_unlock_moves_current_and_keeps_first_group`、`Dangling_submission_pointer_fails_closed_without_writes` |
| 〃 | 是否曾經提交核章（HasSubmittedSignature，終身事實） | 由 SIGNATURE_LOG 是否有新系統提交列推得 | 等價 | `Signed_school_edit_invalidates_managed_submission_and_keeps_its_history` |
| 〃 | 目前適用性版本（CurrentApplicabilityRevision） | SIGNATURE.`APPLICABILITY_REVISION`、`EXPECTED_REPORT_COUNT`、`APPLICABILITY_SOURCE_REVISION`、`APPLICABILITY_ESTABLISHED_AT_UTC` | 部分：只有讀取，初始化與變更未搬 | `Http_summary_fails_closed_when_assignment_evidence_expects_more_reports` |
| ReportCheck | 每校每表冊一列、對應的表冊 | FORM_UNIVERSITY（新表）＋FORM | 等價 | `Configured_school_check_get_reads_completed_result_from_legacy_tables` |
| 〃 | 資料版本（DataRevision） | FORM_UNIVERSITY.`DATA_REVISION`，目前為 nvarchar(128) | **差異 D3**：已裁定放寬，WI-06-0081 實作 | 見第 5 節 |
| 〃 | 資料版本的來源 | 原型也沒有接上來源（`IInitialSchoolAssignmentSource` 註冊為 Unconfigured）。裁定（2026-11-24）：整期初始化時先填固定的初始版本；資料版本的產生方式（統計處批號或內容雜湊）留到 Q02「誰認定資料實際異動」決定時，和精準再檢核（C07）一起處理 | 未搬（隨初始化） | — |
| 〃 | 回覆版本、目前回覆、PENDING/COMPLETED 狀態、列版本 | `RESPONSE_REVISION`、`CURRENT_RESULT_KEY`、`CHECK_STATUS`、`ROW_VERSION` | 等價 | `Stale_etag_after_committed_response_is_version_conflict_and_keeps_first_result`、`Withdraw_deactivates_result_with_serial_and_records_delete_history` |
| CheckResponseHistory | 每個回覆版本一列，不再更動：資料版本、意見、操作者、時間 | RESULT_LOG＋`RESPONSE_REVISION`、`DATA_REVISION`、`EVENT_TYPE`、`ACTOR_*`、`RECORDED_AT_UTC` | 寫入：等價；查詢 API：**未搬** | `History_write_failure_rolls_back_result_check_requirement_and_sequence`、`Service_login_cannot_overwrite_response_history` |
| 〃 | 意見（nvarchar(max)，應用層上限 200 個字） | RESULT/RESULT_LOG.`COMMENT` nvarchar(200)，以 UTF-16 計算 | **差異 D2**：已裁定接受 | `Comment_exceeding_legacy_utf16_width_is_rejected_not_truncated` |
| AuditEvent | 操作者、操作、資源、前後版本、原因、requestId、時間 | 寫進各表的 *_LOG：FORM_LOG（關閉／建立／更新，含 `CLOSE_REASON`）、RESULT_LOG（回覆／撤回）、SIGNATURE_LOG（提交）、SYS_B_FILE_LOG（刪檔）、ATTEMPT_LOG（檔案儲存） | 已搬的操作：等價；其餘操作：未搬 | `Committed_creation_has_matching_form_and_immutable_audit_snapshot`、`Close_updates_form_serial_and_matching_legacy_audit`、`Configured_patch_updates_legacy_form_serial_and_matching_audit` |
| IdempotencyRecord | requestId 綁定主體、請求內容雜湊、原回應快照、有效期限 | 分散在各操作的 log：FORM_LOG.`REQUEST_ID`；RESULT_LOG.`REQUEST_ID`；ATTEMPT.`REQUEST_KEY_SHA256`、`REQUEST_PAYLOAD_SHA256`、`REQUEST_EXPIRES_AT_UTC`；FILE_LOG.`DELETE_REQUEST_KEY_SHA256`。重送時由 log 快照重建原回應 | 已搬的操作：等價 | `Replay_returns_original_committed_snapshot_after_form_changes`、`Expired_creation_receipt_is_not_replayed_and_history_remains`、`Another_subject_cannot_obtain_the_creation_receipt`、`Same_request_id_with_changed_comment_is_rejected_without_writes`、`Same_deletion_request_replays_without_another_tombstone` |
| VerificationStage | 期程的開放與截止時間 | STAGE_WINDOW（新表） | 內部讀取：等價；stages API：**未搬** | `Expired_stage_rejects_create_without_allocating_or_writing`、`Early_closed_stage_rejects_create_without_allocating_or_writing` |
| 〃 | 建立時間與目錄版本（004） | — | **未搬** | — |
| ReportConfig | 表冊設定、同期同階段同報表唯一、OPEN/CLOSED、關閉時間 | FORM＋`RESOURCE_ID`、`CLOSED_AT_UTC`、`ROW_VERSION`；`FORM_KEY` 唯一 | 等價 | `Different_requests_for_the_same_business_form_create_only_one_configuration`、`Closed_form_reads_updated_serial_version_and_utc_close_time` |
| 〃 | 顯示順序、建立時間、更新時間 | FORM.`DISPLAY_ORDER`、`CREATED_AT_UTC`、`UPDATED_AT_UTC` | 等價 | `Configured_patch_updates_legacy_form_serial_and_matching_audit` |
| 〃 | 建立時的目錄版本（CatalogRevision，內部稽核用） | FORM_LOG 建立紀錄的 `CATALOG_REVISION`（WI-06-0080，裁定 D4） | 等價 | `Concurrent_identical_creates_commit_once_and_return_the_same_snapshot`、`Committed_creation_has_matching_form_and_immutable_audit_snapshot`、`Catalog_revision_mismatch_rejects_creation_before_any_sequence_allocation` |
| ReportConfig 清單 | 分頁清單 | — | **未搬** | — |
| SignatureUploadAttempt | 上傳前預先寫入、之後不再更動的檔案清單（manifest），以及上限檢查 | ATTEMPT（新表）；產品帳號只能新增 | 等價 | `Prepared_attempt_reserves_file_ids_without_changing_legacy_signature_facts`、`Product_account_cannot_rewrite_or_delete_reserved_attempts` |
| 〃 | 檔案儲存觀測 | ATTEMPT_LOG（新表） | 等價 | `Storage_observation_is_recorded_once_per_run`、`Second_file_storage_failure_records_attempt_without_any_submission` |
| SignatureSubmission | 整組提交：attempt 唯一、需求版本、總表版本、manifest 雜湊、操作者、學校版本 | SIGNATURE_LOG＋`SIGNATURE_SUBMISSION_KEY`、`SIGNATURE_ATTEMPT_KEY`（唯一）、`REQUIREMENT_REVISION`、`SUMMARY_SHA256`、`EXPECTED_FILE_COUNT`、`SIGNATURE_AFTER_VERSION`；檔案放 SYS_B_FILE | 等價 | `Http_upload_commits_group_to_legacy_signature_file_and_log_tables`、`Retry_after_second_file_failure_commits_exactly_one_group` |
| 〃 | 檔名 | SYS_B_FILE.`FILE_NAME` varchar(150)，cp950 編碼；manifest 保存完整檔名 | **差異 D1**：已裁定增設 nvarchar 檔名欄，WI-06-0082 實作 | `File_name_the_legacy_column_cannot_hold_is_rejected_not_altered` |
| SchoolSignatureEvidence | 核章證據：觀測到的需求版本與已提交的需求版本 | SIGNATURE_LOG 提交列加上 SIGNATURE 的目前指標；失效規則：需求版本提高，或這組缺檔 | 等價（新系統提交） | `Editing_a_check_after_upload_invalidates_the_committed_group`、`Withdrawal_after_upload_commits_and_invalidates_the_group` |
| 〃 | 從舊系統匯入的核章證據 | 期初切換裁定：本期不會出現；出現就 fail closed | 已裁定 | `Old_system_signature_in_current_period_is_data_anomaly_and_fails_closed`、`Current_period_have_file_without_a_managed_submission_is_an_anomaly` |
| SignatureAttachmentDeletion | 刪除意圖、requestId 唯一、每個檔只能刪一次、待清理與重試 | SYS_B_FILE（成員改為 ACTIVE=N）＋SYS_B_FILE_LOG 墓碑與增強欄位 | 等價 | `Deleting_one_file_removes_content_keeps_tombstone_and_leaves_group_incomplete`、`Content_store_outage_keeps_invalidation_and_a_pending_tombstone`、`Pending_clean_up_is_completed_by_reconciliation` |
| 〃 | 前一份與待處理的證據指標（PreviousEvidenceId／PendingEvidenceId） | 不需要：缺檔本身就讓這組失效 | 等價（表示方式不同） | `Re_upload_after_deletion_needs_no_unlock_and_restores_a_complete_current_group` |
| 核章歷史讀取 | 清單、單筆、附件下載 | 由上面各表組成 | 等價 | `History_*` 共 6 例 |

### 4.2 未搬的表（11 張）

| 原型表 | 職責 | 舊表候選位置 | 狀態 |
|---|---|---|---|
| SchoolApplicabilityRevision、SchoolApplicabilityMember | 適用性版本，以及每版包含哪些表冊 | 目前版本放在 SIGNATURE.`APPLICABILITY_*`，表冊成員用 FORM_UNIVERSITY.`IS_APPLICABLE`、`APPLICABILITY_GENERATION`；歷史版本的成員清單尚未設計 | 未搬 |
| SchoolApplicabilityChange | 單校適用性變更：前後版本、核章失效、稽核 | 尚未設計 | 未搬 |
| PeriodSchoolRoster、PeriodSchoolRosterRevision、PeriodSchoolRosterMember | 每期學校名單、名單版本、統計代碼 | 尚未設計（可能以 SBRD_UNIVERSITY_MTL 為來源） | 未搬 |
| UnlockGrant | 解鎖授權：範圍、原因、建立時的需求版本、被哪次提交用掉 | 尚未設計 | 未搬（下一輪） |
| SourceChangeReceipt、SourceChangePair | 來源資料變更收據、各檢核前後的資料版本與需求版本 | 尚未設計 | 未搬 |
| BatchRespondOperation、BatchRespondItem | 批次回覆的作業與項目狀態、requestId、保存期限 | 尚未設計 | 未搬 |
| ReminderRequest、ReminderAttempt | 提醒意圖、收件人與內容快照、寄送嘗試 | 可能以 NOTIFY／NOTIFY_LOG 為基礎，尚未設計 | 未搬 |

## 5. 能力差異與裁定

| 代號 | 裁定（2026-11-24） | 實作 |
|---|---|---|
| D1 | (b) SYS_B_FILE 與 SYS_B_FILE_LOG 增設 nvarchar 檔名欄保存完整檔名；`FILE_NAME` 改存資料庫轉換後的 cp950 版本（無法表示的字變成 `?`，超長在完整字元處截斷） | WI-06-0082 |
| D2 | (a) 接受舊表以 UTF-16 計算 200 的限制 | 已生效，不需改動 |
| D3 | (a) FORM_UNIVERSITY 與 RESULT_LOG 的 `DATA_REVISION` 放寬為 nvarchar(max) | WI-06-0081 |
| D4 | (b) FORM_LOG 建立紀錄保存目錄版本 | 已完成（WI-06-0080） |

裁定前的原始比較：

| 代號 | 原型能力 | 舊表路徑現況 | 選項 |
|---|---|---|---|
| D1 | 檔名長度不限（只要求是合法的 Unicode），任何字元都可以 | `FILE_NAME` varchar(150) cp950；無法完整存入時回 400 | (a) 接受限制；(b) SYS_B_FILE 增設 nvarchar 檔名欄，`FILE_NAME` 只存 cp950 可表示的版本 |
| D2 | 意見最多 200 個 Unicode 字元（例如 emoji 各算 1 個字） | nvarchar(200) 以 UTF-16 計算，emoji 等字元算 2 個單位；超過回 400 | (a) 接受限制；(b) 加大 RESULT／RESULT_LOG.`COMMENT`；(c) 另增設 nvarchar(max) 意見欄 |
| D3 | 資料版本長度不限 | 上限 128 個字，超過回 400 | 需要先確認來源資料版本的實際長度，再決定 |
| D4 | 保存表冊建立當下的目錄版本（內部稽核） | 只比對、不保存 | (a) 接受；(b) FORM_LOG 增設欄位保存 |

## 6. 業務規則變更：禁止 emoji（WI-06-0078）

使用者裁定（2026-11-24）：學校填的意見與上傳的檔名都禁止含 emoji，程式碼與測試資料也不得出現 emoji 字元。之後再裁定，管理者填的表冊關閉原因、解鎖原因、適用性變更原因也一併禁止（WI-06-0079）。

- 這是應用層規則，原型與舊表路徑同樣適用，不是兩者之間的差異。
- 判定方式見 `pre-upload-check-commands.md`。
- 被拒絕時回 400 REQUEST_INVALID。

## 7. 尚未完成的「先封存再降級」

以下增強功能已經套用，但還沒有先封存再降級的腳本：

- form-audit
- form-config
- form-create-audit
- form-create-receipt-index
- form-update-audit
- school-scope
- 基礎的 FORM_UNIVERSITY、STAGE_WINDOW 候選

已經有腳本的：

- form-catalog-revision（WI-06-0080）
- result-response
- signature-upload
- signature-submission
- signature-deletion

## 8. 驗收方式

- 每搬一項功能，就在同一輪把對應列改為「等價」並填入測試名稱，同時刪除該功能的原型元件。
- 全部列都是「等價」或「已裁定」、第 5 節每項都已裁定、第 6 節清單清空之後，才能宣稱舊表路徑與原型等價。在那之前，最後一步「刪除 verification schema」不得執行。
