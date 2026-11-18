# WI-07-0034 測試原始碼保全與案例對照

- 原檔：`src/verification/tests/IP.Verification.Api.Tests/InitialSchoolAssignmentTests.Http.cs`
- 原始版本：`645bdbb78b0310d8ae4d910d9e38b962351ed7ad`
- 完整原始碼：`InitialSchoolAssignmentTests.Http.before-reduction.cs.txt`
- 原檔與快照 SHA-256：`02a562cad74537070fef984dfdcbe000eb5b9f36365913fe7b8c3c7179b87f78`
- 快照不參與測試編譯，不覆寫。

| 方法 | 刪除的展開參數列 | 保留的證明 | 精簡理由 |
|---|---|---|---|
| `Http_initialize_returns_original_summary_with_server_actor_and_body_request_id` | DataProvider、Workgroup | HTTP 保留 SystemAdministrator 的完整回應與可信操作者；Application 的 `Explicit_management_capability_passes_full_source_including_zero_applicable_school` 保留三角色 | 三角色在這個 HTTP 成功流程只改同一授權輸入，回應／序列化斷言完全相同。 |
| `Http_invalid_ambiguous_or_extra_body_fields_never_probe_source_or_storage` | `schools`、`unlock`、`completed` 三種未知欄位 | HTTP 保留 `parent`、`actor` 兩個外來欄位與其他 JSON／requestId 邊界，並驗零依賴呼叫 | 三種欄位均走同一「未知欄位」解析拒絕分支，無額外契約差異。 |
| `Http_authorization_precedes_malformed_body_and_any_dependency` | school、config-capability、inactive | HTTP 保留 none、other-period、outage 的拒絕／不可用與先驗權順序；Application 的 `Denied_callers_never_read_source_or_receipt_even_with_invalid_request_id` 保留相應角色、操作、活動狀態 | 同一 HTTP 路徑、同一 403 與零讀取，差異由下層完整授權矩陣覆蓋。 |
| `Http_unverified_source_is_unavailable_without_writes` | unknown、old、incomplete | HTTP 保留來源例外的 503／零寫入；Application 的 `Unknown_incomplete_or_inconsistent_source_never_writes` 保留缺失、過期、數量不符及其餘完整性邊界 | 三種來源缺失均映射同一 HTTP 錯誤，資料完整性差異已由 Application 判斷。 |

共精簡 11 個展開執行。這是已逐項定位的第一批，不代表其他參數矩陣均可刪。若保留案例不能抓到上述邊界的回歸，需還原該列而非以總數目標取代缺陷偵測。
