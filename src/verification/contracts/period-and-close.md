# WI-07 固定期程與提前 Close 的交易防護

依據 BR10/11/18、AC16/20/31 與[提前關閉裁定](../../../external/as-is-candidates/verification/review/decisions-progress-and-close.md)。本輪提供候選 schema、期程核心判斷、Close Repository 與回報交易防護；設定建立／更新 API、管理授權接合、核章鎖定、Second 檢核命令及正式驗收仍未完成。

## 固定期程與設定

`002-period-and-config.sql` 增加兩表：

| 表 | 鍵／約束 | 責任 |
|---|---|---|
| VerificationStage | period＋first/second；openTimeUtc < closeTimeUtc | 保存明確時間點，沒有從學年度或舊文字日期猜測時區 |
| ReportConfig | period＋config；period＋stage＋report唯一；FK指向同一期階段 | 記錄表冊作業OPEN／CLOSED、關閉時間及rowversion；First與Second可建立同一報表的不同設定 |

ReportCheck 保持第一階段校期表冊歸屬；新回報按 period＋first＋report 查設定。v1 升版不改既有校期／回報，也不生成假期程或假設定。因此未完成設定對帳的既有 check 可讀但不能新增回報。沒有提供改 ReportId、跨階段搬移、重開或任意變更適用集合的入口。

期程規則採已列 AC16 的截止時刻及之後拒絕：開放時刻包含、截止時刻不包含。輸入為帶時區的確定時間點，內部以 UTC 儲存及比較；同一時間的不同 offset 結果相同。正式管理畫面如何輸入當地時間、期程來源及作業中調整仍待接合與核定。缺期程、缺 First 設定或不合法區間均拒絕寫入。

## Close 持久化契約

`CloseAsync` 接受獨立傳入的可信 actor，以及 name、etag、非空 reason、可選 UUIDv4 requestId。name 必須精確為 `verificationPeriods/{period}/reportConfigs/{config}`。有 actor 不代表具有管理能力；上層仍必須逐次驗證權限，WI-07-0003已提供[Close API](close-api.md)，以明確隔離配置註冊Repository並在Application逐操作驗權；正式權限來源仍未接合。

Close 僅把指定設定標 CLOSED 並保存關閉時間、稽核及成功收據，三者同交易。它不查「所有學校已完成」作前置，也不改任何學校的完成數、回報、歷史、核章要求或其他設定。管理關閉與學校完成是不同事實。沒有從 Close 推導發布或重開操作。

| 結果 | 語意 |
|---|---|
| Committed／Replayed | 新提交成功／相同保存內請求回原收據，重送不再寫稽核 |
| NotFound | 設定不存在；上層先驗權後才可對外揭露 |
| VersionConflict | 非重送且etag已過期，拒絕覆蓋 |
| AlreadyClosed | 持目前etag的新請求作用於已關閉設定，不再產生成功修改 |
| RequestIdReused | 相同主體、操作、目標及requestId的payload不同 |

成功收據含關閉後設定版本、時間、actor及原始reason。requestId鍵包含issuer／subject／操作／name；payload含etag／reason。保存期必須明確傳入，測試5分鐘不是正式政策。保存期外不忽略etag或已關閉狀態；無requestId仍用etag防重寫，但不承諾無限安全重試。

## 並行與截止

回報與 Close 使用 Serializable 交易，固定鎖順序為期程 → 表冊設定 → 校期 → check。Close 只需要前兩層，於設定取得XLOCK；回報保留設定讀鎖至提交，再取得校期XLOCK。不可變綁定先於交易讀取，鎖定後重新核對；避免先拿check鎖再等待校期造成相反鎖序。

回報在取得鎖、辨識成功重送後，再取 SQL Server UTC 時間檢查期程與 Close；不是使用 HTTP 到達時間或入列時間。因此等待鎖後的新回報仍須符合執行時的期間。判定及資料寫入在同一交易，關閉不會插入兩者之間。回報先取得設定讀鎖時，可先完成該交易，Close 隨後生效；Close先取得XLOCK並提交時，後續新回報拒絕且零寫入。

成功回報的原requestId在關閉後重送，可回歷史收據；這不是新回報，也不恢復編輯許可。每次仍須由上層驗權。截止判斷是命令取得所需鎖後、執行寫入前的准入判斷，不宣稱網路回應或磁碟commit必定在截止前完成。

## 升版與恢復

原版001腳本保持不變。Migrator先驗證連續版本與每版腳本hash，再以最後一版schema hash核對現況；只往前套用缺少的版本，記錄該版結構hash。新DDL及版本紀錄同交易，失敗保留原版及資料。空schema回退仍要求全部七張業務表沒有資料；不新增清除有資料環境的功能。

v1升版測試使用原始嵌入腳本及前輪已驗證hash，建置已知舊版本合成資料；檢查升版前後check／school的rowversion、來源版本、完成狀態及版本1紀錄不變。於建立ReportConfig時注入DDL失敗，證明新增VerificationStage亦回滾，然後可重試升版。測試不是拿正式資料或刪除未知資料來演練。

## 驗證界線

- PeriodPolicyTests：精確開放／截止tick、offset等價、缺失／反向區間、Close與精確name；9案先有效RED，6案name解析通過。
- PeriodCloseTests：16案先失敗（未實作Close及舊回報未檢查期程），後驗證真實SQL交易；保留完成／未完成、First／Second隔離、關閉後新回報拒絕、歷史成功重送、相同Close競爭、Close與回報競爭、etag／去重，以及AuditEvent／IdempotencyRecord故障全回滾重試。
- 追加migration測試：v1→v2保留資料、升版故障回滾恢復、期程／階段FK／唯一性／Close狀態約束。這6案的個別RED沒有記錄，不能冒稱所有新增案例都先RED。

合成設定由fixture建立，不代表已完成Create／Update用例或正式目錄、期程來源接合。測試中直接把不同actor傳給Repository只驗冪等隔離，不代表校方可Close，也不構成管理授權驗收。本輪原始API證據為NOT_RUN；後續WI-07-0003已補隔離Close HTTP入口驗證，實際IdentityServer、完整AC、獨立複核及即時進度X09仍NOT_RUN；WI-07維持PARTIAL。
