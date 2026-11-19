# 外部 API 路由與呼叫邊界（WI-15 起適用）

使用者確認 k3s 已有 API、Identity、Notification、Account。`ulist.web` 的實際做法是把服務 URL 放在設定／環境變數，`Infrastructure/Route/API.*` 分檔組合版本化路徑，再以型別化 `HttpClient` 的應用服務呼叫；基底 `AbstractAPIService` 封裝一般 JSON 請求。資訊公開檢核後續介接沿用**路由集中、設定與呼叫分離、型別化 client** 的職責分工。

**API domain／base URI 由容器部署設定注入，不寫死在程式。** 例如 `ulist.web` 的容器以 `ULIST_API_URL` 設定 `BackendUri`；Verification 應為 Identity、Notification、Account 各自提供受驗證的設定鍵，再由 typed client 注入。路由類別只負責版本化的相對路徑及必要的資源 ID 編碼，不包含正式 IP、叢集 DNS 或環境判斷。未設定、非 HTTPS 或不符合信任邊界的 base URI 應在啟動時拒絕；測試環境必須由自己的容器設定指定隔離服務。

| 服務 | 已查到的入口／用途 | 本遷移目前可採用的邊界 |
| --- | --- | --- |
| Identity | 現有 `/api/v1/auth/session` 供驗證 session；Verification 已有 JWT 與 session client | 保留現有 Identity 管理登入；正式 k3s 位址、CA、issuer／audience及角色指派仍須同入口驗證。 |
| Notification | v2 `/api/v2/Mail/preview` 與 `/api/v2/Mail/send`，`OpenDataVerificationReminder` 樣板 | 在單一 Notification route 定義版本化路徑，由型別化 client 保留原始 HTTP 狀態及 `submissionState`，再交給 `NotificationV2SubmissionResult`；任何連線中斷歸 `Unknown`。Q07 核定前不建立待辦派送。 |
| Account | k3s 有獨立 HTTPS Service | 是否提供本功能的收件人／學校指派權威，需核對 Account API 契約，不由帳號清單任取第一人。 |

k3s manifest 顯示 `account-private` namespace 內三個服務的 HTTPS Service 均為 8443，且原 hostPort 分別為 18541／18542／18543。這些只是部署查證線索，**不放進程式常數或預設值**。Verification 的部署網路、跨 namespace DNS、TLS 憑證名稱及服務身分尚未作實際連通驗證；目前工作站的 `kubectl` context 只列出 GKE，不能把靜態 manifest 當作 k3s 即時狀態。實際 base URI 由容器設定提供，驗證 HTTPS、信任鏈與主機名稱後才開啟。不得把 `ulist.web` 的 `ServerCertificateCustomValidationCallback => true` 搬到新服務。

`AbstractAPIService` 的一般錯誤處理把逾時轉為 `RequestTimeout` 並丟棄供應者的 `submissionState`。這不適用郵件：收到 200 且完整收據才是 `Accepted`，明確 `notAttempted` 才是 `Failed`；逾時、空本文或失聯一律保留 `Unknown` 及本地嘗試 ID，禁止自動重試。也不記錄含收件資訊的完整回應本文到一般錯誤日誌。Identity／Account 的 client 可依各自語意設計，不共用郵件派送的結果模型。

使用者已指定寄信驗證**只能使用測試帳號，不得正式寄信**。介接演練須使用隔離郵件 sink、測試帳號及明確允許的測試收件位址；尚未配置時停止 send，不能退而使用 k3s 的正式收件人或既有正式 SMTP。正式 Notification API 的可用性只作契約與路由查證，不構成寄信授權。

靜態來源：`../ulist/src/web/ulist.web/Infrastructure/Route/API.Notice.cs` SHA-256 `5e91d64ee3e59cbde5a280bbdffb0e619179a08aaad0d91235625ed2f5d8ef9e`；`Infrastructure/API/AbstractAPIService.cs` SHA-256 `8cc804da3409a798a2dea1d89c97f1b25b4f16ca316d718b6b91e85c6ea31cc8`；`Configurations/Registry/ServiceCollectionExtension.cs` SHA-256 `efe7f542a891fe7d65e002d057873340ee851d2d8fb0e2ecf80d38dca335a1cf`；`/home/cys/core/operations/server/k3s/manifests/80-account-private.yaml` SHA-256 `cb9815f7acdffc76e9579ce3cce286ba6e6dae8699f35bb24e643a15e7a91a55`。未讀取 Secret、未呼叫正式寄信端或修改 k3s。
