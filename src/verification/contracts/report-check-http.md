# 個別表冊 Get HTTP 與產品接合

狀態：WI-07-0026 candidate。產品路由、授權 filter、Application、DI 與[隔離 SQL](report-check-sql.md)已接合；ListReportChecks、回報／撤回命令、正式外部來源及完整驗收仍待完成。

`GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}` 對應 GetReportCheck。依 [AIP-131](https://google.aip.dev/131)，以 name 識別資源並直接回傳資源本身，無額外 GetResponse envelope。依 [AIP-122](https://google.aip.dev/122) 的資源參照方式，currentResponse 回傳歷史資源 name。查閱日期 2026-11-18；本輪並非全面 AIP 合規認證。

## 請求與設定

沿用 IdentityServer 消費端、有效 session 與 `ReadReportCheck` 精確能力。伺服器由已驗證 actor feature 取得操作者，名稱只取路徑。Get 不綁定 body，且不接受任何 query 參數；身分與資源能力先於 query 驗證／存在性查詢。Application 在查詢前後再驗權；被撤權時不回資源或查無結果。

沿用 `VerificationProgress:Mode`：預設 Unconfigured 回 503 REPORT_CHECK_UNAVAILABLE；Enabled 必須明確配置正值 MaximumSnapshotAgeSeconds。既有設定驗證拒絕非法 mode、零或負值，沒有新增正式時效預設。這是共用讀取政策，仍不代表 X09 正式時效裁定。

`IReportCheckReadRepository` 經產品 PersistenceRegistration 接合。預設未配置儲存回 503 PERSISTENCE_UNAVAILABLE；IsolatedSql 使用既有 guard，不新增正式資料庫連線、不自動套 migration。沒有註冊測試資料、核章或權限 fallback。

## 成功資源

成功 200 回 name、reportConfig、section、dataRevision、responseRevision、state、etag、allowedActions 與選用 currentResponse。完整機讀 schema 見 [first-stage-read.openapi.json](first-stage-read.openapi.json) v0.4.0。

- section 沿用既有 ReportConfig.Stage 的 API 映射，這個用例限定 first。
- state 為 PENDING、COMPLETED、RECHECK_REQUIRED。dataRevision 原樣保留；responseRevision 使用十進位字串，包含 int64 最大值時不損失精度。
- etag 為原 ReportCheck row ETag；不是校級完整快照版本或寫入許可。
- currentResponse 只有目前有效完成時回傳 `name/responses/{responseRevision}`；Pending、撤回或待重驗時省略。歷史紀錄保留，歷史 Get／List 並未在本輪開放。
- allowedActions 暫只包含 GetReportCheck，沿用已有能力提示做法；未接合的回報、撤回與核章不臆造權限提示。

沒有備註、actor、全校分母或核章狀態輸出。已核章上傳與否不在這個唯讀結果中推導；完整校級進度仍由對應資源提供。所有結果帶 Cache-Control: no-store。

## 錯誤與取消

| HTTP | reason 與條件 |
|---|---|
| 400 | REQUEST_INVALID：名稱或 query 不合法 |
| 401 | IDENTITY_REQUIRED：身分／session 未通過 |
| 403 | ACCESS_DENIED：沒有精確讀權，或查詢期間撤權 |
| 404 | RESOURCE_NOT_FOUND：已知實體不存在，或完整目前集合已排除該表冊 |
| 503 | IDENTITY_UNAVAILABLE／ACCESS_SOURCE_UNAVAILABLE：身分或權限依賴不可用 |
| 503 | REPORT_CHECK_UNAVAILABLE／PERSISTENCE_UNAVAILABLE：讀取政策或儲存未配置／不可用 |
| 503 | REPORT_CHECK_DATA_UNAVAILABLE：目前集合、資料、歷史、設定證據不完整／不一致，或快照過期 |
| 500 | INTERNAL_ERROR：未分類錯誤；既有 middleware 僅回安全追蹤資訊 |

沿用 Google RPC 風格 error envelope 與 ErrorInfo／LocalizedMessage。取消請求沿 RequestAborted 傳至用例及儲存，不製造成功或錯誤 JSON；取消後可再次查詢。

## 驗證與尚缺條件

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0026.json) 區分一般 HTTP 替身測試與真實隔離 SQL 的產品 DI 測試。涵蓋有效／過期歷史、完整序號、授權、撤權、非法輸入、已知移除／未知集合、安全錯誤、取消及真實 SQL 逾時後同 client 恢復。

OpenAPI validator 只證明文件結構合法；產品測試的 JWT/session、權限與資料仍為合成來源。正式 IdentityServer 接合、正式資料來源與核章證據、List／命令、獨立複核及業務驗收未完成，WI-07 維持 PARTIAL。
