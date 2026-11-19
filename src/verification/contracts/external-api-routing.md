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

## EventBus、Seed 與分析器查證（WI-15-0011）

外部服務依操作語意選擇邊界。Identity 的登入／session 驗證及需要即時結果的 Account 查詢，須以受控 HTTPS API 取得當次結果；把查詢改成事件會令授權判斷使用過期資料。催辦郵件是可延後執行的副作用：先在本服務的交易中保存 `ReminderRequest`、收件與內容快照及派送意圖，再由可恢復的背景工作者擷取待辦、先落盤嘗試 ID，最後經 Notification v2 API 派送並保存結果。背景工作者尚未實作，`Queued` 仍受 Q07 政策阻擋。事件可作工作者的喚醒訊號，但資料庫待辦才是可恢復的權威；不能因事件已發布就把催辦標成已寄送。`Unknown` 必須先對帳，不自動重試。

本 repo 的 `src/cli/src/IPWeb.ReportImport.Cli` 引用 `Infrastructure.Seed` 3.2.0，主要用於匯入 DataPipeline；`src/verification` 沒有引用。相鄰 `kernal/Infrastructure.Seed/Event/EventBus.cs` 的 `PublishAsync` 會在目前程序建立 DI scope，從 `SubscriptionManager` 取得 handler 並逐一 await；目前查到的實作沒有跨程序傳輸、持久化佇列或交付確認。因此不能把這個 EventBus 當成 Notification 跨服務派送及故障復原保證，也無需為了路由設定把 Seed 加進 Verification。若未來選用獨立 broker，需另定 outbox、重複投遞、消費者冪等及故障恢復契約。

`research/src/packages/csharp-analyzer/4.0.2` 提供 CSharpRule analyzer（CSR001～003）；`research/src/rules/csharp-test-rule` 提供測試規則 analyzer（CTR001～005）。目前 Verification 的 `.csproj`、`.props`、`.targets` 都沒有引用兩者。CSharpRule 4.0.2 已有發佈與回歸紀錄；CSharpTestRule 的 README 記載結構掃描、真實樣本驗收尚未完成。使用者已要求兩者套用於 Verification；後續須先保留真實程式與測試的原始診斷基線，辨識 static 職責、測試迴圈及同一方法中動作與斷言交錯造成的多重目的，再修正問題與接入建置。不能以關閉規則、降級嚴重度、純拆成更多測試或提高測試數量代替業務情境品質。

WI-15-0011 只加入 `NotificationApi` 設定驗證與集中路由：預設 Disabled，Configured 時要求容器注入 HTTPS 根 URI 和有界逾時；不放正式 domain、不呼叫 send。兩個 API 層關鍵測試驗證設定來源與預設停用。

WI-15-0012 加入只會呼叫 `POST /api/v2/Mail/preview` 的 `NotificationV2PreviewClient`。請求符合 Notification v2 的 `OpenDataVerificationReminder` 型別、收件人、CC 與年度／學校／截止日／核章／表冊 payload；只有完整的 200 預覽回應才回成功，4xx 回拒絕，失聯、逾時及不完整回應回不可用。取消要求會往上傳遞。client 必須由獨立可信測試帳號的 credential source 提供 Bearer；預設來源不提供 credential，因此不會呼叫 Notification。不可轉送學校登入權杖。這是內容預覽的合成 HTTP 接合，沒有公開 API、沒有 send 方法，也沒有正式寄信或正式帳號連線。收件人政策、持久派送與隔離 sink 實測仍受 Q07 與環境門檻限制。

靜態來源：`../ulist/src/web/ulist.web/Infrastructure/Route/API.Notice.cs` SHA-256 `5e91d64ee3e59cbde5a280bbdffb0e619179a08aaad0d91235625ed2f5d8ef9e`；`Infrastructure/API/AbstractAPIService.cs` SHA-256 `8cc804da3409a798a2dea1d89c97f1b25b4f16ca316d718b6b91e85c6ea31cc8`；`Configurations/Registry/ServiceCollectionExtension.cs` SHA-256 `efe7f542a891fe7d65e002d057873340ee851d2d8fb0e2ecf80d38dca335a1cf`；`/home/cys/core/operations/server/k3s/manifests/80-account-private.yaml` SHA-256 `cb9815f7acdffc76e9579ce3cce286ba6e6dae8699f35bb24e643a15e7a91a55`。未讀取 Secret、未呼叫正式寄信端或修改 k3s。
