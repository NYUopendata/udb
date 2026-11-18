# WI-08-0011：回報歷史讀取測試的情境收斂

- 修改前 Git：`e59f3f987ad5a7bb8f5b689f11bae4c96ad64e51`
- 原檔：`src/verification/tests/IP.Verification.Api.Tests/CheckResponseReadTests.cs`
- 完整原始碼：`CheckResponseReadTests.before-scenarios.cs.txt`
- 原始 SHA-256：`42d4d544acaa8bcb4176d5dac48099ba620866bf279f99f71eb76dbe4ad1d5a5`
- 下列三個方法為本次問題範圍。原始檔其他方法未判為錯誤，也未刪除。快照不參與編譯。

| 原始方法與位置 | 原列數 → 現列數 | 保留的關鍵情境 | 不再獨立執行的原始參數列 |
|---|---:|---|---|
| `No_inferred_or_cross_scope_history_authority_and_denial_precedes_existence`，原檔第 57 行 | 13 → 6 | 只有目前表冊讀取權、跨校、跨期、停用帳號、多校歸屬、冒用身分均不得讀歷史；權限拒絕早於存在性查詢 | `none`, `respond`, `school-progress`, `wrong-check`, `wildcard`, `response-grant`, `inactive-grant` |
| `Token_cannot_change_binding_or_continue_after_expiry`，原檔第 140 行 | 11 → 5 | 換人、換表冊、過期、損壞憑證及錯誤用途不得延續查詢 | `issuer`, `legacy-key`, `order`, `version`, `after`, `upper` |
| `Invalid_snapshot_does_not_become_partial_history_or_false_absence`，原檔第 170 行 | 22 → 6 | 跨校快照、缺回報、跨校回報、回報序號錯誤、無效文字與過期快照均不得當成有效歷史 | `config`, `second`, `negative-sequence`, `null-rows`, `extra-row`, `duplicate`, `null-row`, `null-comment`, `empty-data`, `missing-actor`, `empty-issuer`, `empty-subject`, `empty-key`, `future-time`, `zero-time`, `future-snapshot` |

取捨：移除的是逐欄位與近似輸入排列的測試列，並非移除產品的欄位驗證，也不宣稱其餘測試逐一覆蓋這 29 列。`Each_role_requires_its_explicit_history_capability`、授權撤銷、分頁快照固定、已知缺失與取消等獨立行為測試仍執行。若真實缺陷指出某個已移除欄位有獨立失敗模式，再以具名業務情境補測。完整回歸綠燈只證明目前保留情境通過，不替代正式驗收與獨立複核。
