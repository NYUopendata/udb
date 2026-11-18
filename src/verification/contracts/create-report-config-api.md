# WI-07 表冊設定 Create API

提供 `POST /v1/verificationPeriods/{period}/reportConfigs`，經既有JWT／session、精確parent授權、Application重驗權、可信目錄查核及隔離SQL DI執行[建立交易](create-report-config.md)。成功200回ReportConfig本身，沒有success或重複包裝。依[AIP-133](https://google.aip.dev/133)採collection POST與資源body；依[AIP-155](https://google.aip.dev/155)把requestId放在請求參數。官方文件查閱日2026-11-18；不宣稱完整AIP lint或正式接合已驗收。

## 輸入與結果

- route組成唯一parent。body必填report、section、displayOrder；report為目錄參照，section限first／second，displayOrder為int32，不自行造排序預設值。
- query的reportConfigId可省略，由服務生成；requestId可省略，提供時限36字元標準UUIDv4。明確空值、重複query鍵、非標準格式拒絕，不採第一個值或自動修剪。body裡的name、actor、state、etag、createTime、requestId及目錄snapshot都不是權威。
- 成功輸出實際name、report、section、OPEN、etag、displayOrder、createTime及updateTime。Create→Get回同一已持久化資源；Close保留建立metadata並更新狀態、etag與updateTime。
- 每次先驗權再識別保存內重送；重送回原成功快照，即使目錄暫時不可用或設定後來已Close，也不重新建立。不同payload／target重用requestId拒絕，保存期限仍由部署配置明定。

## 權限與存在性

CreateReportConfig能力綁定精確期別parent，不是任意父路徑繼承；School分類拒絕。其他角色仍需可信source提供有效建立指派。filter在body解析驗證前查權限，Application再次驗證；兩次間撤權會拒絕且不查目錄／不寫入。Create不自動授予Get或Close。

依AIP-133，衝突資源不可讀時不得洩露其存在。SQL回傳實際衝突設定給Application內部判讀；若同階段report已存在於不同configId，也必須驗那筆既有name的ReadReportConfig權，不能只驗請求的新name。只有可讀才回409 ALREADY_EXISTS，否則403；權限來源故障503。不把衝突資源內容放入錯誤。

## 錯誤

| HTTP／status | reason |
|---|---|
| 400 INVALID_ARGUMENT | REQUEST_INVALID、REQUEST_ID_REUSED |
| 400 FAILED_PRECONDITION | CATALOG_NOT_ELIGIBLE、STAGE_NOT_CONFIGURED、PERIOD_CLOSED、UNBOUND_CHECKS |
| 401 UNAUTHENTICATED | IDENTITY_REQUIRED |
| 403 PERMISSION_DENIED | ACCESS_DENIED |
| 404 NOT_FOUND | CATALOG_REFERENCE_NOT_FOUND |
| 409 ALREADY_EXISTS | REPORT_CONFIG_EXISTS；與Close的etag衝突ABORTED不同 |
| 503 UNAVAILABLE | IDENTITY_UNAVAILABLE、ACCESS_SOURCE_UNAVAILABLE、CATALOG_UNAVAILABLE、PERSISTENCE_UNAVAILABLE |
| 500 INTERNAL | INTERNAL_ERROR；安全追蹤識別，不輸出SQL、秘密或來源內文 |

所有回應no-store，錯誤沿用ErrorInfo與中文LocalizedMessage。Repository未預期故障仍安全500；沒有把全部SqlException宣稱為可重試503。

## 接合與驗證界線

DI新增ReportConfigCreationService、IReportConfigCreationRepository及IConfigurationCatalog；只有明確IsolatedSql模式使用受保護容器Repository，預設儲存／目錄未配置拒絕。沒有可由請求指定的目錄來源、假資料開關、正式DB模式或自動migration。

一般HTTP測試先記33件缺路由的有效RED，無token既有401一件通過；GREEN後另補requestId前置空白負向。隔離SQL測試走真實產品route、身分管線、filter、Application、DI選定Repository；包含兩階段Create→Get→Close、衝突舊name的讀權、並行重送、catalog失聯後重送、跨期／撤權拒絕、缺期程、截止及末段SQL故障回滾重試。JWT、session及grant／catalog來源仍為合成替身，不是正式IdentityServer／目錄驗收。

建立設定沒有新增學校完成或改動核章。初始期程仍由fixture提供，正式期程設定入口待接續；設定List、全校進度、適用集合變更、核章失效與管理者確認一併解鎖的交易仍待完成。正式來源、業務驗收及獨立複核均NOT_RUN；WI-07保持PARTIAL。
