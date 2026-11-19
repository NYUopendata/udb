# WI-18 隔離環境關鍵情境預演（非正式放行）

本輪只執行與已確認規則直接相關的四個情境、五個測試結果。使用本機專用 SQL Server container、合成 Identity／學校／附件，未接正式資料庫、正式 IdentityServer 或發布、郵件服務。測試來源為當輪 Git `e0eeaa208f6a64aba9c68f078d8ad8f3bc24377f`；完整測試原始碼保留在版控，沒有修改或刪除。

| 情境與需求 | 入口／實際斷言 | 本輪結果 | 證據邊界 |
|---|---|---|---|
| AC23：核章上傳與撤回競爭，兩種提交順序 | `Signature_and_withdraw_serialize_both_commit_orders_without_two_effective_results`；直接呼叫隔離 SQL Repository，驗證上傳先提交時撤回仍成功、撤回先提交時舊上傳拒絕，以及有效收據數不重複 | 2 個順序皆 PASS | 不是正式 HTTP 身分與權限入口；`HasSubmittedSignature` 記曾上傳，不能單憑該旗標宣稱目前仍綠色 |
| AC23／已確認上傳後可修改：撤回再檢核必須重新核章 | `School_can_withdraw_and_recheck_after_upload_until_deadline_and_must_reupload_to_complete`；Repository＋真實隔離 SQL，檢查進度從完成轉進行中、舊請求重送不恢復完成、新檔案組才恢復完成 | PASS | 附件為合成本地檔，尚非正式儲存提供者 |
| AC25：批次已入列、單筆尚未提交時程序中斷 | `BatchHttpProcess_kill_during_uncommitted_write_retains_admission_and_new_host_completes_once`；真實 HTTP 子程序與隔離 SQL，在未提交稽核處 kill，核對交易回滾、新程序只完成一次 | PASS | 僅涵蓋這個故障點及合成兩筆；不代替全 150 校容量、其他斷線點與正式部署恢復 |
| 核章附件第二檔故障與同請求恢復 | `UploadHttp_second_file_failure_stays_yellow_and_same_request_retry_commits_original_group`；隔離 HTTP＋真實本地私有檔目錄，先回錯且進度黃、重送後同組完成 | PASS | 只驗第二檔寫入失敗，非全部檔案／網路失敗排列；正式同等儲存及實檔樣本仍缺 |

執行檔案與原始 TRX 保存在本機 `/tmp/verification-wi18-0001/`，兩個 TRX SHA-256 分別為 `5a57a5dae142a32949dab7801cef64f3cebda27eacede3ab8545d1127faa9506`、`5669a6071e39cae2ac818cf531168c74f21b6e795814aa6a33d8ab82eede3f20`。本文件只記錄上述五個已執行結果；未執行的 AC／E 不沿用這五項綠燈。

WI-18 的正式滿足條件仍未達成：WI-05～17 尚未逐項結案，Q／K、正式同等依賴、獨立資料與 X07／X09 未備齊。正式 API 放行還需要 E1～E15、AC01～AC32 的逐案預期／實際及資料前後狀態、容量門檻、獨立複核與責任人簽認；本輪狀態只能記 `PARTIAL`，不能記 `ACCEPTED`。
