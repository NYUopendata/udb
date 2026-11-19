# WI-18-0003：HTTP 參數矩陣精簡原始碼

- 原檔：`src/verification/tests/IP.Verification.Api.Tests/ReportConfigUpdateApiTests.cs`
- 原始版本：`a43a19e3b1b46030166bbaee025b2fbbc9ae4095`
- 完整快照：`ReportConfigUpdateApiTests.before-reduction.cs.txt`
- 原檔與快照 SHA-256：`c3862e5860845e226118a36085f496b4b0a0ef09f97937d7cc40d70f6a65c59a`
- 快照置於編譯樹外，不覆寫、不編譯。

| 方法 | 精簡前／後 | 保留的 HTTP 關鍵案例與理由 | 其餘差異的依據 |
| --- | ---: | --- | --- |
| `Query_mask_presence_and_resource_body_reach_application_without_losing_zero` | 12／6 | 零值、空 mask、明確清零、`*` 加不可變欄位、輸出欄位偽造、body 偽造 mask | 整數邊界、重複 mask、null 與省略差異由 `ReportConfigUpdateTests` 對應的 Application 契約測試；HTTP 保留 JSON 型別與傳輸代表案例。 |
| `Immutable_fields_become_current_binding_assertions` | 3／1 | 省略 mask 時不可變欄位仍成為目前綁定條件 | 明確 mask 與 `*` 綁定由 Application 的 wildcard／selected immutable 測試；同一 HTTP 轉換無需三次。 |
| `Invalid_query_does_not_call_repository` | 13／5 | 未知欄位、尾逗號、重複 query key、大小寫、偽造 actor，皆為 400 且零寫入 | 其他 mask 形狀由 Application 的 invalid mask 測試；其他未知 query key 與 actor 走相同 HTTP 拒絕分支。 |
| `Invalid_body_rejected_without_storage` | 7／3 | 缺 ETag、JSON 語法錯、ETag 型別錯，皆零寫入 | top-level null／陣列與其他無效 ETag 值為同一拒絕結果；ETag 格式由 Application 專測。 |
| `Display_order_requires_json_int32_or_null` | 5／2 | 字串及整數溢位兩種傳輸型別邊界 | bool、浮點與陣列同為非 Int32 形狀；Application 保留數值邊界。 |
| `Only_explicit_non_school_update_capability_is_accepted` | 4／2 | 管理者成功、學校 403 | `ReportConfigUpdateTests.Exact_non_school_capability_supplies_verified_actor_to_atomic_write` 保留資料提供者與作業小組權限判定。 |
| `Denial_precedes_body_query_and_repository` | 8／3 | 無授權、跨期、錯操作，皆先拒絕且零寫入 | Application 的 `Missing_update_capability_never_looks_up_or_changes_config_even_with_invalid_payload` 保留停用帳號、跨設定、父層、其他操作等差異。 |

共精簡 30 個 xUnit 展開執行。此數字僅用來核對變更，**不代表少了 30 個業務需求，也不作品質指標**。該檔其餘測試未審查，不以本次處置推定其必要性。若實際缺陷顯示某被精簡的輸入具有獨立 HTTP 行為，應從快照還原為具名關鍵案例。
