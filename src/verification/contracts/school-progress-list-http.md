# 全校進度清單 HTTP 入口

WI-07-0020 接合 `GET /v1/verificationPeriods/{period}/schoolVerifications`、DI 與 [OpenAPI](first-stage-read.openapi.json)。它使用既有 [List Application](school-progress-list.md) 與 [同交易 SQL Reader](school-progress-list-sql.md)，沒有重新實作計數或核章規則。

## 請求與回應

路徑期別是唯一 parent；query 中 actor、parent、school 或計數等額外欄位不改變執行 context。身分來自 IdentityServer token／session 驗證，HTTP filter 先查精確期別 ListSchoolVerifications 能力，Application 再取得目前逐校 ReadSchoolProgress 範圍。School 角色仍須唯一合法學校對照，不能用跨校 grant 擴大本校讀權。

| Query | 綁定及判準 |
|---|---|
| pageSize | 省略或0採明確配置；負值400；超最大值截斷。空字串、小數、溢位及前置空白拒絕 |
| pageToken | 不透明且受完整性保護；無效、過期或上下文不符400；續讀可改pageSize |
| filter | 僅 school／state 等值與 AND，採既有白名單；非法語法400 |
| orderBy | statisticalCode,name 為預設；其他既有允許排序詳見 Application 契約 |

上述任一欄位重複出現即400，避免不同元件對多值的解讀不一致。HTTP先驗權再解析query，Application在查詢前與投影完成後重驗權；不由token代替授權。

成功回 `schoolVerifications` 陣列與 `nextPageToken` 字串。每筆直接使用單校 Get 的完整資源投影，保留三色／無需檢核、核章狀態、版本、原因、共同觀測時間與時效；不輸出個別表冊、備註或操作者。allowedActions目前仍只有已授權的Get提示，不推算尚未提供的寫入能力。沒有totalSize、校名或猜測的學校主檔URI。名單排序使用來源統計代碼，但此版資源仍沿用Get欄位，不擅自新增未接合的主檔展示資料。

已知空名單、空授權交集或合法篩選無結果回200空陣列，末頁token為空。名單／任一可讀校進度未知、過期或無法查證回503，不回假空頁或部分資源。缺名單來源不能證明期別不存在，故此入口不將它轉404。各頁重新取得當前一致集合，沒有跨頁固定歷史快照保證。

此入口採 [AIP-132](https://google.aip.dev/132) 的集合GET與回應結構、[AIP-158](https://google.aip.dev/158) 的不透明分頁及重新驗權，查閱日2026-11-18。AIP-132建議可List者看到相同集合；本專案依既有授權契約採逐校可見集合，這是已列明的專案差異，不宣稱完全符合所有AIP。

## 配置與 DI

| 設定 | 必要條件 |
|---|---|
| VerificationProgress | Mode=Enabled，MaximumSnapshotAgeSeconds為明確正整數 |
| VerificationLists | Mode=Enabled，正整數DefaultPageSize／MaximumPageSize且max不小於default，正整數TokenLifetimeSeconds，Base64表示的32-byte共用金鑰 |
| VerificationPersistence | Unconfigured拒絕資料讀取；IsolatedSql只接受既有專用容器、資料庫與機器防護 |
| ISignatureEvidenceVerifier | 可靠來源實作；預設無法確認。非零適用學校不可把預設false解讀為未上傳 |

進度或分頁任一Mode為Unconfigured，清單runtime不啟用；已授權請求回503 SCHOOL_PROGRESS_UNAVAILABLE。格式不合法的Enabled設定沿用啟動驗證拒絕啟動。沒有內建正式頁數、金鑰或X09時效；測試50／200／60秒是fixture。單校Get不要求啟用分頁，既有設定清單不要求啟用校級進度。

正式環境需要共用且受控保存的token金鑰；本輪只接合配置，不建立或提交正式金鑰，也不將fixture金鑰升格。API啟動不執行migration、名單匯入或任何資料寫入；沒有新增正式資料庫模式。

## 錯誤與快取

所有成功及錯誤回no-store；使用既有error.code／status、ErrorInfo及zh-TW LocalizedMessage。

| 狀態 | 原因 |
|---|---|
| 400 | REQUEST_INVALID：名稱、query或cursor無效／續讀上下文改變 |
| 401 | IDENTITY_REQUIRED：token／session不成立 |
| 403 | ACCESS_DENIED：缺集合能力、失效或途中撤權 |
| 503 | IDENTITY_UNAVAILABLE／ACCESS_SOURCE_UNAVAILABLE：身分或授權來源不能確認 |
| 503 | SCHOOL_PROGRESS_UNAVAILABLE：清單所需進度／分頁配置未啟用 |
| 503 | PERSISTENCE_UNAVAILABLE：儲存未配置或已分類SQL故障 |
| 503 | SCHOOL_PROGRESS_DATA_UNAVAILABLE：名單或可見校進度不可信／過期 |
| 500 | INTERNAL_ERROR：其他未預期例外；不輸出SQL、token或內部例外 |

取消依既有管線傳遞，不製造成功空頁。SQL及外部核章來源的例外邊界沿用前輪，沒有新增自動重試或其他寫入副作用。

## 證據界線

一般測試走真實ASP.NET路由、身分消費管線、filter、Application與傳輸，以合成資料來源驗證五種進度、頁數／篩選／排序、四角色、集合與逐校權限、重複query、撤權、cursor與未知資料。IdentityServer session是替身，不能視為正式IdentityServer接合。

獨立SQL suite透過產品DI連到真正隔離容器，驗證150校、Get一致、改頁數／篩選排序／名單變更失效cursor、目前逐校範圍、途中撤權、缺名單／核章／verifier、空名單，以及兩次真實SQL逾時503後同一HTTP客戶端恢復。測試只注入授權／核章／session，不替換產品SQL Repository。現行資料庫未讀寫。

結果見 [WI-07-0020](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0020.json)。這是產品HTTP入口在隔離環境的驗證；正式名單Writer／來源、IdentityServer／授權映射、實際附件、X09、業務驗收與獨立複核仍未完成，WI-07保持PARTIAL。
