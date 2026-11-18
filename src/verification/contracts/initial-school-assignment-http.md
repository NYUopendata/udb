# 初始學校適用集合的 HTTP 入口

WI-07-0023 將[初始建立用例](initial-school-assignment.md)與[隔離 SQL 原子建立](initial-school-assignment-sql.md)接入產品 HTTP／DI。[OpenAPI 0.1.0](initial-school-assignment.openapi.json)為候選契約；正式來源、IdentityServer 接合、核章證據與獨立驗收仍未完成。

## 操作與請求

`POST /v1/verificationPeriods/{period}/schoolVerifications:initialize`

此操作依 [AIP-136](https://google.aip.dev/136) 的集合自訂方法表達一次整期初始化，operationId 為 InitializeSchoolVerifications；parent 取路徑的 verificationPeriods/{period}，集合名稱固定。不使用單筆 Create 假裝建立整期集合，也不允許逐校請求把個人可見清單當完整名冊。查閱日 2026-11-18。

JSON body 必須是物件，可為 `{}`；唯一選用欄位是 `requestId`。省略或 null 表示不保留請求重播；提供時須為36字元的 UUID v4。拒絕重複屬性、錯誤型別、不合法 UUID、其他 body 欄位及任何 query 參數；parent、actor、學校名單、完成結果、核章及解鎖不能由呼叫者注入。

依 [AIP-155](https://google.aip.dev/155)，requestId 屬於請求，並依目前配置的保存期限重播原成功摘要；重播仍須目前管理能力，不能取得其他 issuer／subject／期別的回執。資料來源後來不可用或內容改變，不改寫原本成功摘要。無 requestId 或回執過期時，既有資料仍禁止重新初始化；不會重建或覆寫。

## 身分、授權與回應

沿用既有 IdentityServer token/session 消費端。HTTP filter 先驗證期別及 InitializeSchoolAssignments 精確管理能力，再解析 body。Application 在讀回執前重驗權，新來源讀取後又確認目前權限；已核章調整／解鎖不由這個能力推導。School 角色禁止執行；其他角色仍須相同期別的明確能力。

成功及有效回執重播均回200，根欄位為 initialization，包含 parent、rosterRevision、schoolCount、reportCheckCount、sourceRevision、createTime、etag。64位元的 rosterRevision／reportCheckCount 以十進位字串輸出，時間為 UTC。這是**原始建立摘要**，不是目前完成進度；沒有完成計數、核章有效宣告或個人回報。

| HTTP／canonical status | ErrorInfo.reason | 行為 |
|---|---|---|
| 400／INVALID_ARGUMENT | REQUEST_INVALID | 請求不合法，未讀來源或寫入 |
| 400／FAILED_PRECONDITION | STAGE_NOT_CONFIGURED、PERIOD_CLOSED | 尚未設定 First 或已截止，零寫入 |
| 401／UNAUTHENTICATED | IDENTITY_REQUIRED | 未驗證，不查授權／來源／儲存 |
| 403／PERMISSION_DENIED | ACCESS_DENIED | 缺少目前精確管理能力，零寫入 |
| 409／ALREADY_EXISTS | INITIAL_ASSIGNMENTS_EXIST | 既有事實須走恢復或調整流程；不回現有學校資料 |
| 409／ABORTED | INITIAL_ASSIGNMENT_CONFIG_CHANGED、INITIAL_ASSIGNMENT_SOURCE_EXPIRED | 交易內設定／來源前置已不成立；整筆回滾，重新請求須由伺服器取得新來源 |
| 503／UNAVAILABLE | INITIAL_ASSIGNMENT_UNAVAILABLE、INITIAL_ASSIGNMENT_SOURCE_UNAVAILABLE、PERSISTENCE_UNAVAILABLE、ACCESS_SOURCE_UNAVAILABLE、IDENTITY_UNAVAILABLE | 配置、來源、儲存或身分／授權暫不可用，不能當空成功 |
| 500／INTERNAL | INTERNAL_ERROR | 安全追蹤識別，不輸出 SQL、帳密或原始例外 |

來源在 Application 檢查時已缺漏／過期回503；進入 SQL 後因等待而超過有效時間回409。所有回應 no-store，錯誤沿用 ErrorInfo／zh-TW LocalizedMessage，不回部分建立摘要。取消沿用既有 middleware 的取消處理，不偽造完整回應。

## 明確配置及預設

- VerificationInitialization:Mode 預設 Unconfigured；已授權且格式正確的請求回 INITIAL_ASSIGNMENT_UNAVAILABLE。Enabled 必須設定正整數 MaximumSourceAgeSeconds；非法配置拒絕啟動。
- 來源預設 UnconfiguredInitialSchoolAssignmentSource，拒絕新建立。產品沒有註冊合成名單、legacy 帳號 join 或資料版本猜測；正式 adapter 必須另行接合。
- 儲存沿用 VerificationPersistence 的 Unconfigured／IsolatedSql 及 IdempotencyRetentionSeconds。IsolatedSql 只允許既有 guarded 容器，沒有正式 DB 模式或啟動時自動 migration。
- 重播先讀有效回執，所以已成功請求可在來源暫時不可用時回原摘要；未配置儲存仍不能重播。

測試中的來源年齡與回執期限是合成配置，不是 X09 或正式 SLA 裁定。初始化本身不產生核章證據；非零適用學校的完整進度仍需真實來源，後續集合增減也仍需核章失效及管理者確認解鎖。

## 證據範圍

一般 HTTP 測試驗證三種管理角色、學校拒絕、先授權再解析、撤權、嚴格輸入、錯誤映射、預設不可用及歷史摘要。產品 DI 到真正隔離 SQL 另驗證150校／1,490筆檢核、同請求重播、來源未配置、設定衝突、名單與適用集合的完整交易、回執故障回滾與兩次真實 SQL 逾時後恢復。身分 token/session、授權及完整來源仍為合成替身；來源未知與核章未知的限制沒有被測試 PASS 取消。

結果與命令見 [WI-07-0023](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0023.json)。OpenAPI validator 只證明文件結構；HTTP 與 SQL 是另外的執行證據，不宣稱全面 AIP 合規、正式來源或完整業務驗收。
