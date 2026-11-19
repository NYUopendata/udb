# WI-08-0012：回報命令測試的情境收斂

- 修改前 Git：`6767c7312750ae0d1d38030692e59b5c2a933310`
- 原檔：`src/verification/tests/IP.Verification.Api.Tests/ReportCheckCommandTests.cs`
- 完整原始碼：`ReportCheckCommandTests.before-scenarios.cs.txt`，229 行，SHA-256 `34c34182848f9118f74f41d12574240357405d09dab34826f162ba2e0744a6a8`
- 下列三個方法為此次辨識的重複欄位／近似權限排列。原始檔其他方法及每個 Repository status 的明確映射列仍執行；未列者不推定有錯。

| 原方法與起始行 | 原列數 → 現列數 | 保留的關鍵失敗模式 | 不再獨立執行的原始列 |
|---|---:|---|---|
| `Invalid_authorization_cannot_read_receipt_or_learn_body_validation`，原第 34 行 | 17 → 7 | 管理者代校、跨校、只有讀取權、跨期、停用 grant、主體不符，以及不能拼湊兩筆不完整 grant；全部拒絕且 Repository 零呼叫 | `provider`, `workgroup`, `ambiguous-school`, `no-school`, `withdraw`, `other-check`, `account`, `issuer`, `user-key`, `none` |
| `Authorized_invalid_payload_is_rejected_before_repository`，原第 94 行 | 12 → 6 | 弱 ETag、空白資料版本、無效 Unicode、備註超限、requestId 版本及 variant 錯誤；全部在授權後、寫入前拒絕 | `etag-null`, `etag-padding`, `etag-length`, `data-null`, `comment-surrogate`, `id-empty` |
| `Malformed_persisted_success_never_becomes_a_valid_response`，原第 190 行 | 15 → 6 | 缺收據、跨校資源、資料版本錯、當前回報指標錯、操作者錯與未知寫入狀態，均不能封裝成成功 | `format`, `operation`, `config`, `revision`, `state`, `etag`, `unchanged-etag`, `requirement`, `time` |

本輪合計由 44 個參數列改為 19 個具代表性的案例，移除 25 列；沒有把多項斷言放進同一迴圈以隱藏執行數。未移動產品程式或放寬驗證。被移除的欄位及角色不再由這三個方法逐項偵錯；既有綠燈不證明每一欄仍有其他等價測試。若後續缺陷指出獨立失敗模式，應以具名業務情境補回。完整原碼與修改後案例分開保存，方便分析問題特徵。
