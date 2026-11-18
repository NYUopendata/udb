# WI-11-0016 問題測試原碼封存

- 來源提交：`d8a6885558a9bf7980932548824172ddd5f5bb9b`。
- 完整快照保存於編譯樹外，原始碼不覆寫。只列已辨識的過時斷言，未列者不推定有錯。

| 原檔 | 快照 | SHA-256 | 問題定位 |
|---|---|---|---|
| `src/verification/tests/IP.Verification.Api.Tests/PreUploadReportCheckPolicyTests.cs` | `PreUploadReportCheckPolicyTests.cs.before-revision.cs` | `79e588155244f55858b16183331d69ccb31e779cd474c36150d2406e061197f3` | 曾上傳即需解鎖的政策斷言已被截止前可修改裁定取代 |
| `src/verification/tests/IP.Verification.Sql.Tests/BatchItemExecutionTests.cs` | `BatchItemExecutionTests.cs.before-revision.cs` | `2d2363086526262f338fa5ecc6222354c7c717cdc202966dfe5b4c7d1b532825` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.cs` | `PreUploadCheckCommandTests.cs.before-revision.cs` | `0aec2e13f58546b9786eb12dc69e25bd66983323088c8c1c20935e7600a3f796` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.Http.cs` | `PreUploadCheckCommandTests.Http.cs.before-revision.cs` | `f71cc74cf51e0ecc985e8966ba76fe7d5ac12824cb8cd701c103e5780c81c554` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureSubmission.cs` | `PreUploadCheckCommandTests.SignatureSubmission.cs.before-revision.cs` | `632a9a2825a67692bfd54b4784c1bbc9a798b6e786a263a7f26d452651a3b51b` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureUploadHttp.cs` | `PreUploadCheckCommandTests.SignatureUploadHttp.cs.before-revision.cs` | `d55712f9f7c30235452a72da7b6d005a8c12a0d5e8bbb0c5d423d934729f564e` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.PostUnlock.cs` | `PreUploadCheckCommandTests.PostUnlock.cs.before-revision.cs` | `24d7d560f9bc0671e7367f4e96da78e3837f0a08be98e0246b9204fa574ecc77` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.Reseal.cs` | `PreUploadCheckCommandTests.Reseal.cs.before-revision.cs` | `47b165022935df15300df056b79cccd2dfbf3abb39c88f1fc376270611ee5f1b` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.UnlockGrantReads.cs` | `PreUploadCheckCommandTests.UnlockGrantReads.cs.before-revision.cs` | `393ca3a1e34e17af5134f25cfff1068a4fd3fbf9a0bce8cb5c3ad835843583ce` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SourceChangeRecheck.cs` | `PreUploadCheckCommandTests.SourceChangeRecheck.cs.before-revision.cs` | `e1122e8c5b9595d82b7b59767bcc36562a3f5078546a5b2f51054c0d36710ee8` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SourceChangeContinuous.cs` | `PreUploadCheckCommandTests.SourceChangeContinuous.cs.before-revision.cs` | `188283ee8460de992406100d88400ec3f0d4bebe1a95a7718a30983486b8f38b` | 上傳即鎖定或人工 HasSubmittedSignature 狀態的斷言需依新規則逐項核對 |

## 本輪實際失敗案例與修正對照

原始完整檔保留於上表；以下只標註本輪完整 SQL 初跑的 15 個失敗案例（其中參數化案例按實際執行計數），未列案例不推定為錯誤。

| 案例／參數 | 原始問題 | 修正判準 |
|---|---|---|
| `Every_failed_precondition_preserves_all_facts(submitted)` | 直接把旗標改為已上傳、無簽章證據，預期舊鎖定 | 資料不完整，回 `DataUnavailable`；不變更事實 |
| `Product_http_transaction_precondition_failure_leaves_all_facts_unchanged(submitted)` | 同上且預期 `CHECK_LOCKED` | 回 `REPORT_CHECK_DATA_UNAVAILABLE`，HTTP 503 |
| `BatchItem_rechecks_current_business_preconditions_without_mutating_domain(submitted)` | 同上且預期批次舊鎖定 | 單筆回 `DataUnavailable`，維持原始資料 |
| `Signature_commit_persists_whole_group_and_lock_once_and_replays_original_receipt` | 上傳後撤回被拒 | 撤回成功、進度轉黃，舊提交重播不恢復核章 |
| `Signature_and_withdraw_serialize_both_commit_orders_without_two_effective_results(uploadFirst=true)` | 先上傳時撤回被拒 | 先上傳後撤回成功；反向次序上傳仍因檢核未完成拒絕 |
| `UploadHttp_create_ignores_output_fields_returns_actual_actor_and_metadata_locks_and_replays_original_resource` | HTTP 撤回預期 `CHECK_LOCKED` | HTTP 撤回成功，進度轉黃且既有提交保留歷史 |
| `Reupload_consumes_unlock_and_relocks_even_without_a_check_change(modifyCheck=true/false)` | 重傳後再次鎖定 | 期程內檢核可再次修改，核章立即失效 |
| `Unlock_get_reflects_current_deadline_and_consumption_without_mutating_history` | 解鎖紀錄 consumed 後預期舊鎖定 | 期程內可修改，解鎖紀錄仍為 consumed |
| `Single_check_unlock_allows_only_that_school_check_and_keeps_progress_verifiable` | 解鎖範圍被當作學校唯一可修改範圍 | 期程內其他表冊也可改；保留證據及進度驗證 |
| `Batch_items_use_same_unlock_scope_and_keep_partial_success(REPORT_CHECK)` | 範圍外批次項預期失敗 | 截止前兩項都可成功；部分成功仍由其他失敗條件覆蓋 |
| `Forged_pending_unlock_evidence_without_matching_audit_cannot_authorize_edit` | 偽造證據預期舊鎖定 | 偽造證據回 `DataUnavailable` 且不修改資料 |
| `Signed_school_can_recheck_only_changed_report_then_reseal_and_lock_again` | 未異動表冊與重傳後仍預期禁止修改 | 兩者均可修改；核章與進度依當前證據計算 |
| `Source_change_waiting_on_signature_commit_reopens_only_new_check_after_upload` | 新來源異動後其他表冊預期禁止修改 | 可修改，且來源異動與上傳順序維持一致 |
| `Consecutive_source_batches_keep_both_changed_checks_open_until_school_reseals` | 重傳後兩張表冊預期鎖定 | 截止前可撤回，完成退為進行中 |

補充：問題測試的完整原始碼是 `HEAD` 的 `d8a6885558a9bf7980932548824172ddd5f5bb9b` 版本；後續修正保持編譯樹中的測試可執行，沒有刪除案例以使總數下降。
