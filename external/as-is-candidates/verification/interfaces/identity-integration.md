# WI-02 IdentityServer 接合查證

status: candidate / source-verified；round: WI-02-0001。這是既有登入服務的消費端接合準備，不新增登入系統，也不修改 IdentityServer。

來源：本 repository `736b4ed9807106bbcd96021903941a2dd3b1f1d4`；相鄰 [identity-server](../../../../../identity-server/AGENTS.md) repository `0a360e774c47b9883c1b8ea95ab3416af8561806`，讀取時工作樹乾淨。逐檔與行錨點雜湊見 [state.json](../state.json) 本輪 `source_evidence`；相鄰來源路徑以 UDB repository 為相對起點。

本輪沒有啟動服務、讀取正式設定值、登入、連線資料庫或呼叫任何端點；以下是程式事實，尚非已部署模式或跨服務驗收。

## 已確認的接合事實

| 項目 | 來源事實 | Verification 的處理邊界 |
|---|---|---|
| Provider 選擇 | `IdentityProviderSettings.Read` 支援 InMemory／Udb；未設定預設 InMemory。`CustomServiceCollection` 依 UsesUdb 註冊不同認證服務。 | 不由專案名稱推定部署已用 Udb；測試須明列 provider。不能將另一模式的 claim 當 Udb 必有欄位。 |
| 共通 JWT | TokenService 產生 sub／name／jti／auth_ver／iat／nbf，issuer、audience、期限由設定取得；RSA provider 使用 RS256。 | 主體採已驗證的 issuer＋sub，name／email 僅作顯示；不讓請求 body 指定稽核操作者。公鑰驗簽，不複製簽章私鑰。 |
| Udb 主體與舊鍵 | UdbAuthenticateService 以安全主體 GUID 當 sub，以帳號 UserId 當 name；附加 user_key、可用的 group_key、permission、role。UdbIdentityRepository 以 SYS_B_USER_SECURITY.SUBJECT_ID 查 USER_KEY。 | **sub 不等於 USER_KEY**。已有可信 user_key claim 可作舊資料授權查詢的輸入，不以姓名、email 或 GUID 字串猜舊鍵，也不另建一份帳號對應機制。 |
| 另一模式 | AuthenticateService＋UserClaims 產生 email／institutionId／universityId；角色來自 UserRoles 關係，而非 User.Roles。 | institutionId 是 Guid；universityId 是 StatId。這組欄位不是 UdbAuthenticateService 的輸出，不能作為 Udb 模式的學校授權捷徑。 |
| 學校對應 | Legacy UserExtended 從 PrimarySid 取舊 user key；SysUserService.GetUserGroupUniversity 以 active SYS_B_USER.USER_KEY，經 ORGAN_ID＝SBRD_UNIVERSITY_MTL.STAT_UNIVERSITY_ID 取得 UNIVERSITY_KEY。 | 這是候選唯讀對應來源；新服務須拒絕缺失／歧義，不沿用 FirstOrDefault 任選一筆。表冊與內部任務授權另外判斷，不能只有學校相同就放行。 |
| 權限 claim | UdbAuthorizationReader 依群組、功能及明確操作授權產生 permission；AccountOperationCatalog 的已知值是 account.*。 | 不能把 account.users.update 或 Administrator 直接當成學校檢核權。Verification 操作能力及資源指派由本服務的已核定契約解析；M14 禁止管理者代校填寫仍生效。 |
| 登入狀態有效性 | SecurityServiceRegistry 禁止 inbound claim 自動改名，驗 issuer／audience／簽章／期限，ClockSkew=0；要求唯一有效 sub、非空 GUID auth_ver，並查 IsAccessTokenActiveAsync。狀態查詢失敗即拒絕。 | 不能只驗簽就宣稱沿用完整失效機制；隔離驗收須涵蓋帳號／授權變更後的失效與依賴不可用。 |
| 現有 session 入口 | AuthController 有受 Authorize 保護的 GET `api/v1/auth/session`，成功回 204 並設 no-store；部署 base path 另由環境設定。 | 可作消費端登入狀態查證的現有介接候選，無需新增登入端點。正式 URL、issuer／audience、公鑰與隔離服務實測留在 WI-05 接合驗收。 |

## 供 API 設計使用的責任分工

1. **身分驗證**：接受既有 IdentityServer 簽發的 bearer token；驗證設定與簽章、期限、主體及登入狀態。資料庫、帳密與登入流程由原服務管理，Verification 不代管。
2. **操作者解析**：保留 issuer／sub 作稽核身分；Udb profile 的 user_key 是可信 token 內的舊帳號識別。學校與資源識別由服務端解析並驗權，拒絕用請求自填 actor 或 school 覆蓋。
3. **操作與資源授權**：區分校方檢核、管理設定／解鎖、Second 內部檢核。依實際資源的校期、階段與表冊／任務指派判斷；同校共享完成不擴大操作權。
4. **狀態規則**：期程、核章鎖定、撤回與資料版本屬 Verification，不因 token 具有效角色而跳過。管理者解鎖不產生代填權限。

這是根據 BR01／09／13／14 與既有來源形成的接合提案，不核定新角色名稱、不擴寫 account.* 權限目錄，也不把 IdentityServer 的安全表納入本次資料搬移 schema。

## 四類主要使用者的映射（WI-02-0002）

使用者已確認[學校、表冊資料提供者、作業小組、系統管理者](../review/02-requirements-and-flow.md#primary-actors)為本功能主要使用者。這是業務分類確認，尚非 IdentityServer 已存在四個對應role的證據。

API授權分開判斷可信主體、操作能力與資源範圍。學校依本校與負責表冊操作；表冊資料提供者的供數責任不產生代校回報權；作業小組與系統管理者分別配置能力，不以單一Administrator代表兩者。前述Udb模式的user_key／group_key可供權限解析使用，但account.*權限不直接轉為Verification操作權。

使用者於2026-11-18確認Second由作業小組執行內部檢核；學校不參與。作業小組仍須具對應任務權限；僅具表冊資料提供者或系統管理者身分不取得Second檢核權。此業務責任已定案，實際claim與任務授權映射仍須查證。這不是新增登入角色或供數工具需求，也不改變資料修正另行處理、管理者不得代校檢核及核章上傳即結束的規則。

## WI-05 的驗證範圍與尚缺條件

沿用 AC01／15／18，實作前列獨立案例：合法主體、缺 token、錯 issuer／audience、過期或錯簽章、缺失／重複主體、失效 auth_ver、session 依賴不可用、跨校／無表冊權、管理者代填、學校呼叫 Second、作業小組有／無對應任務權、僅具資料提供者或系統管理者身分呼叫 Second。每個寫入拒絕都要證明零異動；已通過身分驗證不等於具有資源權。

可以先完成介接抽象、明確 profile 的合成 token 案例、資源授權與已確認核心規則的隔離實作。測試用 issuer／公鑰及合成帳號必須標示測試來源，不以樣本設定取代部署設定。

| 缺口 | 真正阻擋的動作 | 不阻擋的工作 |
|---|---|---|
| 部署 provider、issuer／audience、公鑰／輪替及 session 完整 URL | WI-05 真實服務接合與正式驗收 | 契約、隔離測試環境與驗證失敗的測試設計 |
| Verification 操作能力與學校／表冊／內部任務指派映射 | 相應實際授權規則的放行；不得套用 account.* 猜測 | 基於已確認角色邊界的應用層介面與拒絕案例 |
| 真實去識別化身分及授權案例 | WI-05 接合驗收與 WI-18 API 授權斷言結案 | 明確標示合成資料的單元與隔離測試 |

本輪新增的是可追溯來源證據，以上缺口不是整體工作阻擋。下一步可繼續 WI-02 的指定介接查證，或依已核定依賴政策使用這份成果進行 API 契約／隔離環境準備。未執行的接合、產品測試與獨立複核均維持 NOT_RUN。
