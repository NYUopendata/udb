# WI-09 標準 Operation 查詢

本輪接合 [批次 Application](batch-respond-application.md) 與 SQL 完整帳本讀取，提供 GetOperation。批次受理 HTTP、host 執行／恢復及 ListOperations 後續接續；目前未提供受理入口，不把已建立帳本等同正在由 host 執行。

## 標準與序列化

依 [AIP-151](https://google.aip.dev/151)、[標準 Operations](https://github.com/googleapis/googleapis/blob/master/google/longrunning/operations.proto) 及 [ProtoJSON](https://protobuf.dev/programming-guides/json/)。使用官方 Google.LongRunning 3.5.0 的 Operation、Google.Api.CommonProtos 2.17.0 的 Status／ErrorInfo／LocalizedMessage；不複製 Operation 定義。Grpc.Tools 2.85.0 在建置時產生本服務 metadata／response payload，無新增 gRPC 服務或 Google Cloud 呼叫。

- GET `/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}`，HTTP 200 為 Operation 本身。
- metadata 為 Any，`@type=type.googleapis.com/udb.verification.v1.BatchRespondReportChecksMetadata`。包含 parent、totalCount、succeededCount、failedCount、pendingCount、items、failedRequests、createTime、可選 completeTime。
- items 保留原始 0 起算 index、原請求 name 與 PENDING／RUNNING／SUCCEEDED／FAILED。failedRequests 以原 index 的十進位 JSON key 映射 google.rpc.Status。
- 執行中 done=false，無 response／error。已確認的逐筆成功／失敗仍記在 metadata，未知 Running 計入 pendingCount。
- 正常終態 done=true、僅 response；Any 型別為 `type.googleapis.com/udb.verification.v1.BatchRespondReportChecksResponse`，successfulResults 含 index、reportCheck。全數逐筆失敗仍可正常結束並回空成功清單。
- 作業級故障 done=true、僅 error，metadata 保留已確認結果及未完成狀態。讀到損毀帳本時無法驗證投影，回 HTTP 503，不新造一筆作業級故障或寫入帳本。
- response 內 reportCheck 使用既有資源欄位；responseRevision 依 ProtoJSON Int64 規則為十進位字串，避免大整數失真。allowedActions 為空：歷史結果不表示目前可讀／可改；CurrentResponse 與 ETag 是當時提交值。
- done、零計數、index=0、空集合明確輸出。未設定的 message／oneof 與 optional 欄位省略；時間使用 RFC3339 UTC。官方 JsonFormatter 加本服務型別 registry 序列化，測試以官方 JsonParser／Any.Unpack 反向解析。

## 驗權與錯誤

每次查詢使用現有 IdentityServer bearer／active-session 管線。ReadBatchOperation 必須精確對應 SchoolVerification parent；四種角色仍需明示 grant，School 仍須唯一對應該校。BatchRespondReportChecks、單筆 Respond 或其他 parent 權限均不能替代。可讀者不必是原始提交者，不重新啟用或查詢歷史作者帳號。

HTTP filter 先驗權，再由 Application 在讀取前後驗權；等待資料庫期間被撤權時，即使資源不存在，也回 403。Get 不接受任何 query override；name 必須 canonical。回應與錯誤一律 no-store。取消查詢只取消讀取，沒有取消作業的副作用。

Status.code 是 canonical 數字，不是 HTTP code；沒有外層 HTTP error.status。每個 Status 提供固定英文 message、ErrorInfo（domain=verification.udb、reason）及 zh-TW LocalizedMessage。只投影公開分類，不包含 SQL 例外、原始 comment、actor、token、attempt、去重雜湊或保存期限。

| 逐筆分類 | canonical code | reason |
|---|---:|---|
| 輸入錯誤／識別重用 | 3 | REQUEST_INVALID／REQUEST_ID_REUSED |
| 無權限 | 7 | ACCESS_DENIED |
| 授權來源／資料不可確認 | 14 | ACCESS_SOURCE_UNAVAILABLE／REPORT_CHECK_DATA_UNAVAILABLE |
| 不存在 | 5 | RESOURCE_NOT_FOUND |
| ETag 衝突 | 10 | ETAG_MISMATCH |
| 資料版本、期程、關閉或鎖定 | 9 | DATA_REVISION_CHANGED／PERIOD_NOT_OPEN／PERIOD_CLOSED／REPORT_CONFIG_CLOSED／CHECK_LOCKED |
| 已確認儲存回滾 | 13 | BATCH_ITEM_STORAGE_ROLLED_BACK |

作業級 Internal／Unavailable／CorruptJournal 分別映射 13／14／15，reason 為 BATCH_OPERATION_FAILED／BATCH_OPERATION_UNAVAILABLE／BATCH_OPERATION_JOURNAL_CORRUPT。這是已保存的作業級分類映射，不表示讀取會把未知結果判為失敗。

未實作的 List（GET collection）、Delete、Cancel、Wait（`:wait` HTTP 綁定）在驗證目前 parent 權限與必要 name 格式後回 501 UNIMPLEMENTED／METHOD_UNIMPLEMENTED，不查詢是否存在、不刪除、不取消、不推進。List 仍列為 WI-09 待交付，不能以此回應結案。

## DI 與驗證邊界

`VerificationBatch:Mode=Enabled` 與正整數 MaximumItems，加既有 VerificationPersistence:IsolatedSql、guarded connection／machine／正值 IdempotencyRetentionSeconds，接合 SqlBatchRespondRepository。未設定時拒絕為 PERSISTENCE_UNAVAILABLE。MaximumItems／保留期限沿用 repository admission policy 契約；Get 不套用新上限或變更既有保留時間。測試的 10／300 秒僅 fixture 設定，非正式業務值；本輪不開放 HTTP admission。

[OpenAPI](batch-operation.openapi.json) 記錄本輪入口與標準形狀。一般 HTTP 測試使用現有 synthetic identity、grant／repository fixture；SQL 測試使用真實容器、實際 DI／Application／SQL、synthetic 身分與 grant。正式 IdentityServer／授權來源及 host 恢復尚未驗證；[真實子程序恢復](batch-process-recovery.md) 證據仍屬隔離範圍。資料庫 schema v9 未改。
