# 核章前回報／撤回 HTTP 入口

WI-08-0005，接合[應用層命令](pre-upload-check-commands.md)與[原子持久化](pre-upload-command-persistence.md)，[OpenAPI 候選](report-check-commands.openapi.json)可單獨檢查。業務仍依[既有 API 規格](../../../external/as-is-candidates/verification/review/03-api-contract.md)及已確認需求；本輪沒有新增核章後解鎖規則。

## 請求與回應

- POST `/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}:respond`，JSON body 為必填 etag、dataRevision，以及可選 comment、requestId。
- POST 相同 ReportCheck 名稱的 `:withdraw`，JSON body 為必填 etag、可選 requestId。
- name 與學校取自 canonical 路由；操作者取自既有 Udb IdentityServer token／session 驗證及伺服器權限來源。body 中 actor、school、name、state 或其他未知欄位都不能覆寫它們。撤回中的未知 comment／dataRevision 欄位忽略，不轉成回報或清除舊備註。
- 不接受 query 參數，包括 query requestId；requestId 屬本次操作 body，可省略或 null，提供時須為 UUIDv4。備註省略／null 視為空字串，其他原文保留；候選上限 200 個 Unicode scalar，依應用層契約檢查。
- 成功回 200 與原始提交時的 ReportCheck，版本序號以十進位字串表示。Respond 為 COMPLETED 並帶 currentResponse，Withdraw 為 PENDING 且省略 currentResponse；其他歷史不刪除。重送可回目前狀態改變前的歷史結果，不得把它當現在最新讀取。
- allowedActions 回空陣列，是保守提示，並非完整能力清單。寫入成功不推定額外 Get 或後續寫入權，也不為補提示在提交後重新驗權、把已知成功改稱失敗。既有 Get／List 的讀取提示行為保留。

表冊有問題仍可完成檢核，問題備註隨不可變歷史保存；來源修正仍是另外的供數流程。校內另一有權帳號可撤回共享完成，稽核記錄實際撤回者，不改寫原回報者。

## 授權及配置

HTTP filter 在模型解析前確認精確 School／operation／resource 能力，Application 再查目前授權後才進入儲存。每次重送都走這兩層驗權；管理者、作業小組、資料提供者不能代校操作。來源失效、跨校或只有 Read／另一操作權限時均不查 receipt、不寫入。

沿用 `VerificationPersistence:Mode=IsolatedSql`、ConnectionString、ExpectedMachine 與明確正數 IdempotencyRetentionSeconds；DI 使用 `SqlPreUploadCheckRepository`，沒有把舊低階 `SqlReportRepository` 接到 HTTP。SQL guard 僅允許已授權的本地遷移容器。Unconfigured 模式使用拒絕操作的 Repository，授權後回 503。沒有正式 DB 模式或 HTTP 自動升版。

本命令不依賴校級查詢的 freshness／分頁配置。交易本身讀取鎖定集合、期程與 SQL 時間；Get／List 仍各自受原有配置及核章證據規則限制。曾核章或歷史未知不能由此入口當成可寫；上傳後有效解鎖與來源異動流程交 WI-11／12／13。

## 錯誤

| HTTP／canonical status | ErrorInfo.reason | 意義 |
|---|---|---|
| 400 INVALID_ARGUMENT | REQUEST_INVALID、REQUEST_ID_REUSED | 請求不合法，或相同 requestId 已用於不同內容 |
| 400 FAILED_PRECONDITION | DATA_REVISION_CHANGED、PERIOD_NOT_OPEN、PERIOD_CLOSED、REPORT_CONFIG_CLOSED、CHECK_LOCKED、CHECK_NOT_COMPLETED | 資料版本、期程、作業狀態或核章前操作條件不成立 |
| 401 UNAUTHENTICATED | IDENTITY_REQUIRED | 身分／session 不成立 |
| 403 PERMISSION_DENIED | ACCESS_DENIED | 缺精確有效學校操作權；先於內容驗證與存在性查詢 |
| 404 NOT_FOUND | RESOURCE_NOT_FOUND | 已驗權目標不存在，或已不在目前適用集合 |
| 409 ABORTED | ETAG_MISMATCH | 資源已更新，須重新讀取並評估後續操作 |
| 503 UNAVAILABLE | IDENTITY_UNAVAILABLE、ACCESS_SOURCE_UNAVAILABLE、PERSISTENCE_UNAVAILABLE、REPORT_CHECK_DATA_UNAVAILABLE | 依賴或必要事實無法確認，不能當空資料或成功 |
| 500 INTERNAL | INTERNAL_ERROR | 未預期錯誤／不合法持久化結果，含安全追蹤識別 |

錯誤使用 error.code、status、英文 message、ErrorInfo 與 zh-TW LocalizedMessage，回應 no-store，不回 SQL、憑證、原始例外或用戶備註。沒有內建盲目重試；提交結果不明時保留原 requestId／內容對帳。

方法表達依 [AIP-136](https://google.aip.dev/136)，版本衝突依 [AIP-154](https://google.aip.dev/154)，請求識別與有限保存期依 [AIP-155](https://google.aip.dev/155)，錯誤結構依 [AIP-193](https://google.aip.dev/193)；查閱日 2026-11-18。這些指引不替代業務裁定，也不表示全量 AIP lint 或 Google 認證。

## 驗證與未完成事項

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0005.json)區分：既有 OpenAPI 文件結構驗證、產品 ASP.NET HTTP 搭配合成權限／儲存替身、產品 HTTP／DI 到真實隔離 SQL。SQL 案例使用合成資料，包含同校不同帳號實際稽核、回報／撤回歷史與重送、撤權後拒絕、業務前置條件零修改、receipt 故障完整回滾及相同請求恢復、真正 SQL 逾時與恢復。

正式 IdentityServer／授權來源、來源 adapter、校級進度消費原生未曾核章事實、不可變歷史 Get／List、真正檔案上傳／解鎖競爭、獨立複核及完整業務驗收仍待完成。WI-08 保持 PARTIAL；現行 DB 未存取，未 push。
