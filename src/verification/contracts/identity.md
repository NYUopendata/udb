# IdentityServer 身分消費端

本文件是 WI-05-0001 實作綁定及驗證界線。依[既有來源查證](../../../external/as-is-candidates/verification/interfaces/identity-integration.md)，本服務只消費既有登入，不發token、不代管密碼、不查寫Identity安全表。只實作已查證Udb profile；不能把InMemory的institutionId等欄位套用到Udb。

## 設定與啟動

由受信任的環境設定 `Identity` 區段；環境變數將冒號換成雙底線。repository不提供部署值、私鑰或預設正式主機。

| 設定 | 用途與限制 |
|---|---|
| Identity:Profile | 必須明示 `Udb`；其他或缺省拒絕啟動 |
| Identity:Issuer | 必填；精確比對token issuer |
| Identity:Audience | 必填；精確比對audience，尾斜線不自動視為相同 |
| Identity:PublicKeyPem | 單一SPKI `PUBLIC KEY`，RSA至少2048位；拒絕私鑰及其他PEM區塊 |
| Identity:SessionEndpoint | 管理者設定的完整可信HTTPS URL，含實際base path及api/v1/auth/session；不接受userinfo、query、fragment；不能由請求提供或覆寫 |
| Identity:SessionTimeoutSeconds | 正整數，須可表示為HttpClient timeout；預設5秒是可配置的連線失敗界線，不是核定的業務效能或即時進度SLA |

設定以啟動時快照使用；公鑰輪替目前需受控更新設定與重啟。本輪沒有自動JWKS探索、輪替重疊或正式key配置證據。來源內未找到JWKS／OIDC discovery入口，不能自行猜URL。PrivateKey完全由既有IdentityServer持有；本服務只需要公鑰。

缺必要設定時，即使liveness也不啟動；設定完整啟動後liveness只表示程序存在，並不呼叫session或保證依賴可用。

## 每次請求的處理

1. 接受Authorization bearer header。cookie及query token不作身分來源；不設cookie登入／重新導向或另一套登入入口。
2. JwtBearer驗RS256、可信公鑰、issuer、audience、到期與not-before；ClockSkew為0，必須有到期值與簽章。保留原始claim名稱，不自動映成舊PrimarySid。
3. sub與auth_ver各必須唯一、非空且為D格式GUID；user_key唯一且非空。sub是安全主體，user_key是舊帳號鍵；name只是顯示，不能互換。角色／permission尚不轉成Verification權限。
4. 本地驗證通過後才把同一bearer以GET送往固定session端點。無共享cookie、不跟重新導向、不讀取回應內文、不快取session成功；逐次查證以察覺撤銷。
5. 僅204代表有效；401表示無效身分；其他狀態（包含200、302、403、500）、網路例外及依賴逾時視為不可確認。使用者取消則傳遞取消，不偽造依賴成功。
6. 驗證成功後才進入授權。本輪只設預設身分門檻與403格式；學校／表冊／內部任務授權及稽核操作者模型仍待下一子成果，沒有業務資料入口可據此讀寫。

## HTTP與記錄

| 情境 | 回應 |
|---|---|
| 缺token、本地驗證失敗、session 401 | 401 UNAUTHENTICATED／IDENTITY_REQUIRED；WWW-Authenticate: Bearer |
| session依賴不可確認 | 503 UNAVAILABLE／IDENTITY_UNAVAILABLE；不能退回離線驗簽放行 |
| 已驗證但授權政策拒絕 | 403 PERMISSION_DENIED／ACCESS_DENIED |
| 已驗證但路由不存在 | 404 NOT_FOUND／ROUTE_NOT_FOUND |

錯誤均no-store，採既有ErrorInfo與zh-TW LocalizedMessage，內容不含token、身份資料、依賴回應或內部例外。匿名未知路由現在先回401，這是WI-04主機404基線加入身分門檻後的明確變更；已驗證未知路由仍404。僅liveness明確匿名。測試組件注入的故障Controller另有AllowAnonymous，未編入產品API。

停用session HttpClient預設記錄器，避免記錄轉送憑證。Hosting.Diagnostics保留Warning以上，避免預設request-start把遭拒query內的token記入日誌；不啟用HTTP body/header logging。故障中介層只記安全request id及例外類型。此輪捕捉測試logger確認合成token未出現在已執行案例的日誌，不等於外部代理／部署日誌也已驗證。

## 可重現驗證與限制

使用根目錄README的dotnet build/test命令。IdentityTests生成短期合成RSA金鑰與JWT；TestServer執行真實ASP.NET JwtBearer、授權與JSON回應；只有session HTTP傳輸handler為替身。另檢查正式註冊的HttpClientHandler確實關閉redirect與cookies，未對網路發送token。

涵蓋合法subject／user_key、無token、cookie/query不採用、錯issuer／audience／簽章／演算法、無簽章、無期限、過期／尚未生效、缺失／重複／空GUID、缺失／重複user_key、session撤銷及下次請求即拒絕、非預期狀態、合成網路失敗／逾時、設定錯誤、401／403／503及已驗證404。固定不通過的測試policy只驗證403輸出，不能算跨校、代填或Second資源授權通過。

尚缺：實際issuer／audience／provider／公鑰與輪替配置、完整session部署URL、真實去識別化案例、能力及資源映射、正式接合與獨立複核。沒有啟動相鄰IdentityServer、登入、寫入既有DB、SMTP或任何正式環境驗收。

技術參考：[ASP.NET JWT bearer](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)、[HttpClient重新導向](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclienthandler.allowautoredirect?view=net-10.0)，查閱日期2026-11-18。介接實際語意以既有AuthController及SecurityServiceRegistry來源為依據。
