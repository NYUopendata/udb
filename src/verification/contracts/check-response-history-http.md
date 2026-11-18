# 回報歷史 HTTP／DI

WI-08-0009，接合[歷史應用層](check-response-history.md)與[隔離 SQL Reader](check-response-history-sql.md)。[OpenAPI 候選](check-response-history.openapi.json)可供審查；不代表正式來源接合或業務驗收完成。

## 路由與資料

| 操作 | GET 路徑 | 回覆 |
|---|---|---|
| GetCheckResponse | `/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses/{response}` | CheckResponse 本身 |
| ListCheckResponses | `/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses` | responses 陣列及 nextPageToken |

資源只有不可變欄位：name、comment、dataRevision、responseRevision、actor、createTime。responseRevision 是 Int64 十進位字串，保留超過 JavaScript 安全整數範圍的值；response 路徑只接受正整數且無前導零。actor 明確映射原始 issuer、UUID subject、legacyUserKey，不直接序列化未來可能擴增的內部操作者模型，也不從 request 覆寫。時間為含時區 RFC3339。沒有將歷史變成目前完成狀態、修改權或核章有效性的額外欄位。

Get 不接受 query。List 只接受各一次 pageSize、pageToken、filter、orderBy，欄位名區分大小寫；未知／重複／格式不合法拒絕。有限排序、空 filter、大小上限、固定版本邊界與 token 到期沿用 Application；新回報不插入已開始的翻頁。GET 不定義 request body。

## 身分、權限與設定

沿用 IdentityServer JWT／session pipeline。HTTP filter 將路由解析為精確 ReportCheck parent，驗 `ReadCheckResponseHistory`；不把 response name 當作授權來源，也不把 ReadReportCheck 或 Respond 權限視為歷史能力。Application 於讀前與讀後重驗目前讀取者，因此正常成功請求有 filter＋讀前＋讀後三次授權。校方仍須唯一相符學校；其他角色亦須明確範圍指派。

DI 使用既有 `VerificationProgress` 的明確快照時效與 `VerificationLists` 的明確分頁／token 政策。兩組均 Enabled 才建立歷史用例；即使 Get 不分頁，也不替未配置政策猜預設值。政策未配置回 CHECK_RESPONSE_HISTORY_UNAVAILABLE。Persistence 未配置使用拒絕服務，回 PERSISTENCE_UNAVAILABLE，不回空歷史。

IsolatedSql 模式以既有 target guard 建立真正 SqlCheckResponseReadRepository；HTTP-to-SQL 測試不替換這個 repository。沒有新增正式連線路徑、schema 或假核章證據。

## 錯誤與讀取效果

全部回應帶 Cache-Control: no-store。使用既有 error envelope、canonical status、ErrorInfo 與 zh-TW LocalizedMessage：

| HTTP | ErrorInfo reason | 含義 |
|---|---|---|
| 400 | REQUEST_INVALID | 非法路徑 ID、query 或 continuation token |
| 401 | IDENTITY_REQUIRED | 缺少有效身分或 session |
| 403 | ACCESS_DENIED | 缺目前精確歷史讀權或查詢中撤權 |
| 404 | RESOURCE_NOT_FOUND | 驗權後確認不存在 |
| 503 | IDENTITY_UNAVAILABLE／ACCESS_SOURCE_UNAVAILABLE | 身分／授權來源暫不可用 |
| 503 | CHECK_RESPONSE_HISTORY_UNAVAILABLE | 明確時效或分頁政策尚未配置 |
| 503 | PERSISTENCE_UNAVAILABLE | 儲存未配置或已知 SQL 可用性故障 |
| 503 | CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE | 歸屬、完整歷史或新鮮度無法確認 |
| 500 | INTERNAL_ERROR | 其他例外，保留安全追蹤識別，不洩漏 SQL、連線或內部路徑 |

已知 parent 尚無回報，List 回空 responses 與空 nextPageToken；Get 回 NotFound。應存在的歷史缺漏不是成功空集合。撤回與移除目前適用集合後仍保留舊回報；原作者與目前讀取者分離。讀取不更新來源、要求版本、歷史、稽核或 receipt。HTTP 取消傳遞到 SQL，釋放後可重新請求；不內部自動重試。

## 驗證界線

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0009.json)區分一般 HTTP 測試替身、真正產品 HTTP／DI 到隔離 SQL、OpenAPI 文件檢查及未執行的正式驗收。SQL 情境透過產品 Respond／Withdraw 建立資料，驗證不同操作者、問題備註、移除後歷史、翻頁期間新增回報、最大 Int64、撤權、逾時與取消後恢復。身分金鑰、session、授權與資料均為合成；不是正式 IdentityServer 接合證據。

首次 SQL 測試建置缺少測試 namespace import，屬編譯失敗，修正後才取得有效 RED。未登入案例可能先沿用現有 401 防護而通過，不冒稱所有新增案例先 RED。

正式 IdentityServer／授權 adapter、legacy 歷史對帳、真實核章／解鎖整合、獨立複核及完整業務驗收仍待完成；WI-08 保持 PARTIAL。現行 DB 未存取，沒有 push。

設計查閱（2026-11-18）：[AIP-131 Get](https://google.aip.dev/131)、[AIP-132 List](https://google.aip.dev/132)、[AIP-158 分頁](https://google.aip.dev/158)、[AIP-193 錯誤](https://google.aip.dev/193)。OpenAPI 結構檢查不等於全量 AIP 或業務驗收。
