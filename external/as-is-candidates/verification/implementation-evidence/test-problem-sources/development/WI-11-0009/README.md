# WI-11-0009 HTTP測試預期錯誤原始碼

原始來源為未提交工作稿，基底 commit `bee11c92925c747e4da778b65c6cf0068f331209`。

SHA-256：`14fa6e566677dd6f8869c7c817cdfc50ad329031800e7f110a8576fd7bda619b`。完整原檔供後續特徵分析，位於非編譯目錄；以下僅標註三個案例，不將其他案例認定為錯誤。

| 案例 | 錯誤預期與原因 | 修正 |
|---|---|---|
| UploadHttp_create_ignores_output_fields_returns_actual_actor_and_metadata_locks_and_replays_original_resource | 硬編碼核章版本為1；fixture的SummaryComplete會完成兩張表，各遞增一次，實際為3。 | 改為明確預期3，仍驗證HTTP以十進位字串回傳實際版本。 |
| UploadHttp_malformed_or_oversized_decoded_groups_are_rejected_before_any_reservation | 要求目錄不存在；啟用DI時LocalSignatureFileStore建構子會建立私有根目錄，空目錄不是附件或核章成果。 | 要求根目錄內沒有任何檔案／項目，保留DB事實不變及零manifest斷言。 |
| UploadHttp_unconfigured_storage_and_stale_summary_do_not_fabricate_success | 同樣把啟用儲存後的空根目錄當成上傳副作用。 | 同上；保留503／400錯誤、DB不變及零manifest斷言。 |

首次新增入口後聚焦測試為5 PASS／3 FAIL；三項都是上述測試斷言錯誤，不是產品儲存失敗。先前路由尚未實作的8項RED仍是HTTP狀態斷言失敗，不能拿來支持這些錯誤的後續預期。未為符合錯誤預期改寫產品規則。

## 補充：重複欄位案例的非單一失敗因素

中間版本完整原碼：`PreUploadCheckCommandTests.SignatureUploadHttp.before-duplicate-fix.cs`；SHA-256：`faf5aac216145cd02cda864313e549f7477d2c31c05fbb0750fba48c978714a8`。該版本已修正上述三項預期，八項聚焦測試通過；隨後原碼複查發現：malformed案例中的重複欄位JSON同時缺少summaryEtag與files，即使移除重複欄位檢查仍會被其他必填驗證拒絕。這是同案例內的另一項測試設計問題，不能用綠燈推論已驗證重複欄位。

修正為完整有效請求僅重複相同summaryEtag，並暫時移除產品重複欄位檢查，確認案例由400變200而失敗；診斷完成後恢復產品檢查。保留其他負例與斷言。
