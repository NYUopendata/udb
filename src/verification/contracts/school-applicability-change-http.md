# 單校適用表冊異動 HTTP 候選契約

WI-07-0041 接合已實作的單校異動 Application 與隔離 SQL 交易；[正式供數接合界線](school-applicability-source-boundary.md)於 WI-07-0043 補明。路由依既有 Google AIP 風格的自訂方法表示資源動作：

`POST /v1/verificationPeriods/{period}/schoolVerifications/{school}:changeApplicability`

路徑指定一校；JSON body 必須提供 `desiredReportConfigs`（**完整**目標表冊資源名稱陣列，可為空）、`schoolVerificationEtag`（校級 Get 的目前 ETag）及非空 `reason`。`requestId` 為選用 UUID v4；省略或 null 不保留重送回執。拒絕額外／重複欄位、錯誤型別、query 參數、跨期或重複表冊。管理者不能傳入學校完成數、核章狀態、來源版本或行為人。成功回 200，內容為校級名稱、適用集合版本、核章要求版本、應檢表冊數、ETag 與更新時間；64 位元版本以十進位字串表示。完全相同的集合不建立新版本。同一 requestId 的有效重送回原摘要，仍重新驗權。

只有作業小組或系統管理者持有此校 `ChangeSchoolApplicability` 精確授權可執行。HTTP filter 先驗證 IdentityServer token／session 和資源授權，再解析 body；Application 在讀回執與交易前重驗權，SQL 交易內再次檢查。來源需提供完整、同一期別且仍新鮮的表冊設定與資料版本；預設來源未配置時拒絕變更。已核章學校的集合異動會換核章要求版本並使舊核章失效。移除表冊保留歷史且不列入新分母；重新加入列待檢，舊回報保留為歷史但不復用。此規則依已核定的使用者裁定。

| HTTP | ErrorInfo.reason | 意義 |
|---|---|---|
| 400 | REQUEST_INVALID、REQUEST_ID_REUSED | 請求不合法或相同識別用於不同內容 |
| 400 | PERIOD_NOT_OPEN、PERIOD_CLOSED | 期程未開或已結束 |
| 401 | IDENTITY_REQUIRED | 身分或 session 不成立 |
| 403 | ACCESS_DENIED | 缺精確管理能力 |
| 404 | RESOURCE_NOT_FOUND | 校級資源不存在 |
| 409 | ETAG_MISMATCH、APPLICABILITY_CONFIG_CHANGED、APPLICABILITY_SOURCE_EXPIRED | 版本、設定或來源時效衝突；重新讀取後操作 |
| 503 | APPLICABILITY_CHANGE_UNAVAILABLE、APPLICABILITY_SOURCE_UNAVAILABLE、SCHOOL_PROGRESS_DATA_UNAVAILABLE、PERSISTENCE_UNAVAILABLE、ACCESS_SOURCE_UNAVAILABLE | 配置、可信來源或儲存暫不可用；不得當成空成功 |

所有回應 `Cache-Control: no-store`，錯誤沿用 Google RPC 風格 ErrorInfo 與繁體中文 LocalizedMessage。`VerificationApplicability:Mode` 預設 `Unconfigured`；`Enabled` 必須配置正整數 `MaximumSourceAgeSeconds`。寫入目前只允許受 guard 限制的本機隔離 SQL 容器，正式資料庫仍唯讀。來源及 IdentityServer 正式接合、並行核章上傳、獨立複核與業務驗收仍未完成。

**原因禁止 emoji**（使用者裁定 2026-11-24）：`reason` 含 emoji 時回 400 REQUEST_INVALID，不寫入；判定同 `EmojiTextPolicy`，見 [pre-upload-check-commands.md](pre-upload-check-commands.md)。
