# 校級進度 Get API

WI-07-0015 接合 [Application](school-progress-read.md) 與 [SQL Reader](school-progress-sql.md)，提供 `GET /v1/verificationPeriods/{period}/schoolVerifications/{school}`。沿用 IdentityServer 消費管線；沒有新增登入流程。這是已實作的候選入口，尚未正式接合或驗收。

## 請求與授權

依 [Google AIP-131](https://google.aip.dev/131)，GET 以資源名稱定位，直接回傳 SchoolVerification，沒有成功 envelope 或額外 GetResponse。錯誤沿用 [AIP-193](https://google.aip.dev/193) 的既有 JSON 表達與 ErrorInfo／zh-TW LocalizedMessage；命名參照 [AIP-140](https://google.aip.dev/140)，查閱日 2026-11-18。未宣稱全部 AIP 合規。

先驗 token 與有效 session，再由 HTTP filter 驗 ReadSchoolProgress 精確校期能力。Application 讀取前再次查權限；兩次之間撤權即拒絕，不查資料存在性。四種角色都須獲明確能力與範圍，校方另受學校歸屬限制。個人表冊讀權既不授予校級讀權，也不縮小校級進度分母。

操作者只來自已驗證身分，校期只來自 route；query 的 actor、school、完成數、顏色等不影響讀取或進度。所有成功及拒絕回應均 no-store。不實作條件 GET／304，ETag 不代表可以修改資料。

## 輸出

完整欄位與 enum 見 [OpenAPI](first-stage-read.openapi.json)。`name` 為校期資源；`school` 目前是該資源的 SchoolId 參照鍵，沒有推造 `schools/...` 外部服務 URI、學校名稱或統計代碼。正式主檔映射仍待來源 adapter 接合與驗收。要求版本以十進位字串輸出，避免長整數精度損失；觀測時間以 UTC RFC3339 輸出。

| 事實 | progressState | signatureState |
|---|---|---|
| 正分母，完成 0 | NOT_STARTED | AWAITING_CHECKS |
| 部分完成 | IN_PROGRESS | AWAITING_CHECKS |
| 全部檢核完成，沒有當次有效核章 | IN_PROGRESS | AWAITING_SIGNATURE |
| 全部完成及當次有效核章 | COMPLETED | SUBMITTED |
| 明確零適用 | NOT_REQUIRED | NOT_APPLICABLE |

前三色由 UI 映射紅／黃／綠；NOT_REQUIRED 顯示「無需檢核」，requiresSignature=false，不列三色。總數、完成數與未完成數來自同一完整集合；沒有個別表冊識別、備註、填表人或檔案參照。

`periodState` 是觀測時點的 NOT_OPEN／OPEN／ENDED。截止時保留原進度，未完成者增加 PERIOD_ENDED_INCOMPLETE；尚未開放加 PERIOD_NOT_OPEN。狀態原因可同時包含 PENDING_CHECKS 或 AWAITING_SIGNATURE。

`allowedActions` 本輪只提示已驗權且已提供的 GetSchoolVerification，不是完整未來作業選單或寫入權限；尚未計算核章、解鎖等命令提示。`freshness=WITHIN_CONFIGURED_LIMIT` 只表示此快照通過目前明確配置，不代表正式即時性門檻已驗收。

## 配置及錯誤

新增 `VerificationProgress:Mode`，預設 Unconfigured。Enabled 必須設定正整數 `MaximumSnapshotAgeSeconds`，沒有內建時效值。未知模式或 Enabled 的零／負值在啟動時拒絕。測試的 60 秒僅供驗證，正式 X09 門檻未裁定。

持久化沿用 VerificationPersistence 的 Unconfigured／IsolatedSql；沒有正式 DB 模式或自動 migration。IsolatedSql 使用真實 SQL Reader，核章來源預設 UnconfiguredSignatureEvidenceVerifier；非零集合若沒有可信 verifier，不輸出進度。實際核章來源尚未提供，不能用資料列或檔案路徑取代確認。

| 狀況 | HTTP／ErrorInfo.reason |
|---|---|
| 缺有效身分 | 401／IDENTITY_REQUIRED |
| 身分來源不可用 | 503／IDENTITY_UNAVAILABLE |
| 無校級能力／撤權 | 403／ACCESS_DENIED |
| 權限來源不可用 | 503／ACCESS_SOURCE_UNAVAILABLE |
| 名稱格式不合法 | 400／REQUEST_INVALID |
| 已驗權後查證校期不存在 | 404／RESOURCE_NOT_FOUND |
| 進度政策未配置 | 503／SCHOOL_PROGRESS_UNAVAILABLE |
| 持久化依賴明確回報不可用 | 503／PERSISTENCE_UNAVAILABLE |
| 缺漏／矛盾／過期／未來快照或核章證據不足 | 503／SCHOOL_PROGRESS_DATA_UNAVAILABLE |
| 未預期依賴例外 | 500／INTERNAL_ERROR，只有安全訊息與追蹤識別 |

未知進度不回成功資源、假 0 或業務三色。WI-07-0016 已補[真實 SQL 命令逾時與恢復](school-progress-failures.md)：可辨識的逾時／重大 SQL 故障轉 503；取消保持取消，未預期錯誤仍為安全 500。實體網路斷線與其他故障注入仍待驗證，不將命令逾時視為所有不可用情境已驗收。

## 驗證範圍

32 項一般 HTTP 案例：31 項先因缺路由或配置失敗；未登入案例在 RED 已通過。完成後驗證真實 ASP.NET pipeline、合成 RS256 token／session、精確授權、撤權、完整彙總、零適用、期程原因、安全錯誤及配置拒絕。另追加 7 項產品 HTTP → 真實隔離 SQL／DI 案例，涵蓋四校矩陣、零適用、未配置 verifier、缺核章觀測及無業務寫入；追加 SQL 案例沒有個別 RED。

證據見 [WI-07-0015](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0015.json)。正式 IdentityServer、學校主檔、授權 adapter、核章檔案、全校清單、正式新鮮度驗收及獨立複核仍未完成，WI-07 保持 PARTIAL。其餘三個首批讀取操作仍未實作。
