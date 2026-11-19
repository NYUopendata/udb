# WI-10-0011：初始化來源測試矩陣精簡

原始完整檔案：`InitialSchoolAssignmentTests.before-scenario-pruning.cs.txt`，取自 Git `9dde464f2351cca2a98cb22135e399339a147e2b:src/verification/tests/IP.Verification.Api.Tests/InitialSchoolAssignmentTests.cs`，SHA-256 `9ec7ae29bab63078c4f0fb5242a64bbd45b59b82df7bdf9860e6006850820b83`。原始碼與註解分開保留；不得覆寫。

問題定位：`Unknown_incomplete_or_inconsistent_source_never_writes` 原有 28 組 `InlineData`，都期望 `SourceUnavailable` 且 `Repository.Writes == 0`。它把欄位組合與業務風險混成同一個 28 列回歸數字。本輪保留 15 列，刪去 13 列；產品驗證規則與正式契約不變。

| 刪去的原參數 | 保留的代表情境／理由 |
| --- | --- |
| `stage-etag` | `revision` 與 `missing-config-etag` 仍驗來源／設定版本證據不足而不建立。 |
| `negative-count`, `null-schools` | `missing-school` 驗校數不完整；`null-school` 驗清單含無效成員，兩種均不寫入。 |
| `check-as-school` | `cross-period-school` 驗校資源不屬於指定期別，`invalid-report-id` 驗不合法路徑。 |
| `blank-code` | 此欄位格式個案不再重複於用例矩陣；其回歸風險保留在原始碼快照，後續須以來源契約審查確認。 |
| `null-reports`, `null-report` | `report-count` 驗表冊集合不完整；`null-school` 驗巢狀清單成員失效。 |
| `duplicate-config` | `duplicate-report` 驗同校表冊映射重複不得建立。 |
| `cross-period-config`, `invalid-config` | `parent`、`cross-period-school`、`invalid-report-id` 保留期別隔離與資源路徑失效的代表案例。 |
| `invalid-data-revision` | `revision` 與 `missing-config-etag` 保留版本不足不得建立的代表案例。 |
| `conflicting-report-config`, `conflicting-config-report` | `conflicting-config-version` 保留兩校共用設定不一致而不得建立的代表案例。 |

保留的 15 列：`missing`, `unavailable`, `parent`, `revision`, `missing-school`, `null-school`, `duplicate-school`, `cross-period-school`, `report-count`, `duplicate-report`, `missing-config-etag`, `invalid-report-id`, `conflicting-config-version`, `old`, `future`。它們分別覆蓋來源存在、身分與版本、全校清單、跨期、表冊集合、設定衝突及時間邊界。這些是輔助完整性測試，S01 的業務驗收仍須正式管理者、真實來源及 SQL／UI 路徑。

此輪只精簡 Application 替身來源的同一失敗映射。若來源契約或資料庫約束證據表明某一刪去的參數有獨立且高風險的拒絕行為，從本快照還原該案例；不可把 13 列減少當作品質成果。
