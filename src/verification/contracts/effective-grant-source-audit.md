# WI-05 有效授權來源接合盤點

狀態：來源程式查證，尚未完成正式接合。此文件只描述目前可讀取的 API 契約與缺口；不以服務程式庫或隔離測試替身推論 k3s 已部署版本。查證時未登入、未讀取正式帳號資料、未呼叫外部 API 或寫入現行資料庫。

## 來源與可用範圍

| 來源 | 可確認的能力 | 對 Verification 的意義 |
|---|---|---|
| IdentityServer `AuthController.Session`、`UdbAuthenticateService.Claims` | 受保護的 `GET api/v1/auth/session` 成功回 204；Udb token 有 `user_key`、條件式 `group_key`，以及功能型 `permission`／`role`。 | 現有消費端已驗 JWT 並逐請求查 session。`user_key` 是查授權的可信識別，claim 本身不是表冊操作許可。 |
| Account API `GET /v1/users/{userKey}` | `UserView` 包含 `Active`、`OrganId`；需 `account.users.read`。 | 可提供帳號與組織資訊的候選查詢，但沒有唯一學校鍵或表冊指派。 |
| Account API `GET /v1/userGroups/{groupKey}`、`/members`、`/groupFunctionAssignments` | 有群組狀態、成員狀態、功能指派；分別需 `account.groups.read`、`account.members.list`、`account.assignments.list`。 | 這些是分頁管理查詢，不能單獨證明同一時點的完整有效指派；功能指派不等於表冊 operator。 |
| IdentityServer `UdbAuthorizationReader` | 登入時讀取啟用群組與功能關係，形成 account 類操作權及授權指紋。 | 用於既有登入與 account 權限，不產生 Verification 的校期表冊、核章或 Second 任務 grant。 |

Account API 查詢路由都要求對應 `account.*` permission；目前沒有對 Verification 開放的逐資源有效授權入口。不能以學校使用者的 token 呼叫管理查詢並假定有權，也不能在 Verification 放置管理者 token 或把 `Administrator`／`account.*` 映為本服務能力。兩個相鄰 repository 的上述程式檔案查證時與各自 HEAD 一致；Account 工作樹有其他未提交文件，未讀取它們作契約。

## 尚無足夠來源的欄位

`IAccessGrantSource` 需要同一可信 issuer／sub／user_key 的啟用帳號、唯一學校鍵及逐操作、逐資源有效 grant。現有 Account API 未提供 `SBR_REPORT_DISPLAY`、`SBR_REPORT_OPERATOR` 的啟用與類型條件，也沒有校期適用集合、作業小組 Second 任務指派或 Verification 管理能力映射。舊 `QA_OPENDATA_STAT_AUDIT_FORM_VIEW` 只展開可見表冊，缺必要啟用條件，不能直接用來補齊。

接合前需有可稽核的**有效授權讀取契約**或經核准的唯讀資料來源，至少明確：

1. 可信呼叫身分與服務間權限，來源版本與部署路由；服務網址由容器設定注入，遵循現有 Ulist 外部 API 連線方式。
2. issuer／sub／user_key 與有效帳號的綁定、唯一學校對應，以及群組／成員／operator／display 的完整啟用條件。
3. First 各操作、核章、管理操作及 Second 任務各自的能力與精確資源鍵；適用表冊集合與個人操作權分離。
4. 無權、停用、歧義、跨校／跨期、依賴不可用及授權撤銷的回應語意；讀取須有可驗證的一致性界線，不能靠多個分頁結果拼湊即時授權。

在來源未提供前，正式註冊維持 `UnconfiguredAccessGrantSource` 的拒絕行為。隔離測試的合成授權僅證明入口驗權順序，不等於正式授權驗收。下一個實作切片應依已核定來源建立 adapter，先驗代表性學校 First、跨校拒絕及作業小組 Second，再做部署接合與撤權驗證；不自行擴寫 Account 或 IdentityServer 的帳號管理職責。

## 原始碼定位

- Account API HEAD `3216cd6657d9cdf8cd5e818b59981197bd616d2f`：`src/Account.API/Http/UserQueryEndpoints.cs`、`GroupQueryEndpoints.cs`、`ResourceDetailEndpoints.cs`，`src/Account.Core/Queries/UserQueryModels.cs`、`GroupQueryModels.cs`，`src/Account.API/Security/AccountSecurity.cs`。
- IdentityServer HEAD `0a360e774c47b9883c1b8ea95ab3416af8561806`：`src/IdentityServer/Controllers/AuthController.cs`、`Applications/Services/UdbAuthenticateService.cs`、`Infrastructure/Repositories/UdbAuthorizationReader.cs`。
- 本服務既有契約：[身分消費端](identity.md)、[資源授權](resource-authorization.md)、[WI-02 授權映射](../../../external/as-is-candidates/verification/interfaces/authorization-mapping.md)。逐檔 SHA-256 與驗證紀錄見本輪證據。
