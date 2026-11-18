# 第一階段表冊清單 HTTP 接合

狀態：WI-07-0029 candidate。接合既有 [Application](report-check-list.md) 與 [SQL adapter](report-check-list-sql.md)，本輪新增產品 HTTP／DI 與隔離 SQL 入口驗證；正式 IdentityServer、權限／目錄來源、業務驗收及獨立複核尚未完成。

## 路由、查詢及輸出

`GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks`。路由組成唯一 canonical parent；不接受 body 綁定。query 只接受 pageSize、pageToken、filter、orderBy，每欄至多一個值；重複或未知欄位均回400，不以 query 的 school／parent／actor 取代伺服器範圍或操作者。

pageSize 缺省或0採明確設定的預設，超上限截斷；負值、空字串、非int32、空白或小數回400。filter 為 section、state、reportConfig 的既有等值白名單；section 僅 first。orderBy 預設 groupOrder,reportOrder,name，另允許 name 或 name desc；完整語意沿用上述 Application 文件，不另造解析器或正式頁數。

200回 reportChecks 陣列與 nextPageToken 字串。每筆使用與 Get 相同 ReportCheckResource：資料版本原字串、回報版本無精度損失的十進位字串、有效狀態及目前歷史參照；Pending／RecheckRequired 省略 currentResponse。allowedActions 暫只包含已實作的 GetReportCheck，不推定回報、撤回或核章權。完整成員名單、內部來源版本、備註與操作者不輸出。

沿用 AES opaque cursor；actor、期校、query、讀權、完整目前集合或排序來源版本改變時拒絕舊 token。續頁可調 pageSize；每頁重新讀取目前事實並驗權，不能視為固定匯出快照。空 nextPageToken 表示結尾。

設計參考 [AIP-132](https://google.aip.dev/132) 與 [AIP-158](https://google.aip.dev/158)，查閱日2026-11-18。採 parent GET、typed collection、無body綁定及opaque分頁。個別讀權交集沿既有專案規格，與AIP-132成功呼叫者通常應看同集合的建議不同；此差異已延續記錄，不聲稱全面AIP驗收。

## 授權與錯誤

IdentityServer token及有效session先於路由操作；VerificationAccess檢查精確校期集合能力，Application再建立同校同期個別ReadReportCheck交集，讀取後重驗。無集合權限時，先回403而不檢查query或資料存在性；權限來源不可用回503。使用 HttpContext 中的伺服器actor，不接受客戶端actor欄位。

全部回應含 Cache-Control: no-store。錯誤沿用既有 error envelope、ErrorInfo與zh-TW訊息：

| 結果 | HTTP／reason |
|---|---|
| 未登入 | 401 IDENTITY_REQUIRED |
| 無集合能力或讀取期間集合撤權 | 403 ACCESS_DENIED |
| 非法輸入、個別範圍變更或游標失效 | 400 REQUEST_INVALID |
| 已授權且已知學校期別實體不存在 | 404 RESOURCE_NOT_FOUND |
| 讀取／分頁設定未啟用 | 503 REPORT_CHECK_UNAVAILABLE |
| 權限來源故障 | 503 ACCESS_SOURCE_UNAVAILABLE |
| SQL未設定或可分類SQL故障 | 503 PERSISTENCE_UNAVAILABLE |
| 完整集合、期程、設定、排序或回報證據未知／不完整／過期 | 503 REPORT_CHECK_DATA_UNAVAILABLE |
| 未分類程式錯誤 | 500 INTERNAL_ERROR，無原始例外內容 |

完整且已知零適用或已知可讀交集為空才回空陣列；個人零權限仍須讀完整集合，不把查詢故障偽裝成零資料。Application亦在回傳已知不存在前重驗權。取消傳到Repository，不當作成功空清單。

## DI 與證據

沿用 VerificationProgress Enabled＋正值 MaximumSnapshotAgeSeconds，以及 VerificationLists Enabled＋明確頁數／有效期／AES key；未設定時關閉入口，沒有硬編碼正式值。SchoolProgressRuntime增加可選CheckListService，既有Get不要求啟用分頁。

PersistenceRegistration 註冊 IReportCheckListRepository：Unconfigured回安全故障，IsolatedSql使用既有guard及SqlReportCheckListRepository。IReportGroupOrderingSource預設Unconfigured，不創造群組順序；正式adapter須由伺服器接合。API不提供改寫來源metadata的捷徑。

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0029.json)區分一般HTTP替身與真實隔離SQL：前者驗路由／query／授權／DTO／分頁／取消；後者透過產品DI驗Get一致、個人交集不掩蓋完整性、未知目錄／成員／排序、已知零適用、排序異動、來源返回時撤權及兩次真實SQL逾時後同client恢復。SQL與授權／目錄之間仍無分散式交易。

OpenAPI v0.5.0標記四個讀取操作為IMPLEMENTED_CANDIDATE；文件驗證不是正式業務驗收。WI-07仍PARTIAL，回報／撤回與核章命令另依工作項目接續。
