# 已定位測試問題與處理清單

本清單對應使用者要求「把你選出來錯誤的測試案例整理成清單」。問題類型是重複的跨層矩陣、沒有契約依據的內部呼叫次數，以及冗餘斷言；不是宣稱這些案例的業務預期全都錯誤。原始盤點見[測試盤點](test-audit-general.md)，第一批修改見[HTTP 精簡與存續覆蓋](test-refinement-report-check.md)。

## 清單 1–9：HTTP，已於 WI-10-0004 修正

來源為 [ReportCheckApiTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckApiTests.cs)，提交 `80c5176ae5fbcff1a60544445fb870e1d089c5f9`。

| 編號 | 原案例或斷言 | 問題與處理 |
| --- | --- | --- |
| 1 | `Read_grant_required_before_storage_and_query_validation("school-only")` | 與 Application 的校級進度權限案例重複；移除 HTTP 參數列，下層保留。 |
| 2 | 同方法 `"respond-only"` | 與 Application 的操作權限案例重複；移除 HTTP 參數列，下層保留。 |
| 3 | 同方法 `"other-period"` | 與 Application 的跨期權限案例重複；移除 HTTP 參數列，下層保留。 |
| 4 | 同方法 `"inactive"` | 與 Application 的停用指派案例重複；移除 HTTP 參數列，下層保留。 |
| 5 | `Explicit_role_read_does_not_add_write_actions` 四角色 | 改為 `Explicit_non_school_read_does_not_add_write_actions`，使用資料提供者代表；原有學校 HTTP 成功案例及 Application 四角色矩陣保留。淨減三案。 |
| 6 | `Get_returns_resource_itself_and_only_valid_history_reference` 的授權三次／讀取一次 | 無公開契約要求這些次數；移除次數斷言，保留正確資源及回應內容。 |
| 7 | 同方法 JSON 欄位數固定八／九 | 移除欄位總數；保留必要欄位值／型別及明確敏感欄位禁止輸出。 |
| 8 | `Revocation_after_lookup_hides_success_and_absence` 的授權三次 | 移除次數，保留讀取中撤權後403及不存在資訊不洩漏的案例。 |
| 9 | 取消請求後重試案例的累計讀取兩次 | 移除次數，保留實際進入／結束訊號、取消結果及重試成功。 |

以上淨減七個展開案例，沒有以迴圈重新包裝計數。前輪五種錯誤注入證據只支持該次修改範圍。

## 清單 10–13：Application，本輪 WI-10-0006 修正

依據為[單筆讀取契約](../../../../src/verification/contracts/report-check-read.md)與[核章總表契約](../../../../src/verification/contracts/verification-summary.md)。兩者要求有效授權、正確目前資料與讀取後再次驗權，沒有規定授權來源或 repository 的正向呼叫總數。

| 編號 | 來源／案例 | 移除的斷言 | 保留的判準 |
| --- | --- | --- | --- |
| 10 | [ReportCheckReadTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckReadTests.cs) `Current_response_requires_matching_data_and_immutable_history` | 授權兩次、讀取一次 | 完成／未開始／需重驗三種狀態、完整資源值、正確讀取對象及讀取前後快照相等。 |
| 11 | 同類別 `Known_removed_check_is_absent_from_current_work_but_history_is_preserved` | 授權兩次 | 當期查無表冊、沒有回傳資源、原快照及歷史保留；剩餘零／九張的變體不變。 |
| 12 | 同類別 `Revocation_or_outage_during_read_prevents_success_and_absence_disclosure` | 授權兩次 | 讀取中撤權／授權來源不可用，存在／不存在四種組合必須拒絕且沒有回傳資源。 |
| 13 | [VerificationSummaryReadTests](../../../../src/verification/tests/IP.Verification.Api.Tests/VerificationSummaryReadTests.cs) `Complete_school_summary_contains_all_current_versions_and_exact_comments_without_actor_disclosure` | 授權兩次；完整 Name 相等後再比固定路徑片段 | 完整 Name、校期、要求版本、時間、全部十表、排序、資料／回報版本、備註原文及讀取對象。另有讀取中撤權案例保留。 |

本輪只移除六個斷言，沒有移除方法或參數列，也不為降低報表數字改變測試發現方式。沒有新增業務規則或修改產品程式。

## 保留與驗證限制

越權情境的零讀取、非法輸入時不進依賴、取消優先序、完整性矩陣、全校完成門檻、版本失效及實際撤權情境皆保留。批次重播只能寫入一次的斷言有明確契約，不屬於本次精簡。

本輪重新建置及執行一般測試，核對完整案例名稱集合與前輪一致；SQL 產品、測試與設定均未修改，沿用 WI-10-0005 的 SQL 回歸證據，不宣稱本輪重跑。實際結果及檔案雜湊見 [WI-10-0006](WI-10-0006.json)。

沒有在本輪再次執行錯誤注入；案例通過不等於已證明全套測試覆蓋充分。完整性41／19種變體及其他入口的解析測試仍待逐項判定，不能先標為錯誤或直接刪除。WI-10 實際產檔、正式來源、業務驗收及獨立複核仍未完成。
