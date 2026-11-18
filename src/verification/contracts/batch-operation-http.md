# WI-09 標準 Operation 查詢

本輪提供批次受理 HTTP、GetOperation 與 ListOperations，接合 [批次 Application](batch-respond-application.md) 與 SQL 完整帳本。[執行 host 契約](batch-execution-host.md) 說明明示啟用、目前原主體解析與持久恢復責任。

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

未實作的 Delete、Cancel、Wait（`:wait` HTTP 綁定）在驗證目前 parent 權限與必要 name 格式後回 501 UNIMPLEMENTED／METHOD_UNIMPLEMENTED，不查詢是否存在、不刪除、不取消、不推進。

## ListOperations 分頁

GET `/v1/verificationPeriods/{period}/schoolVerifications/{school}/operations` 回官方 `google.longrunning.ListOperationsResponse` 的 JSON：operations、nextPageToken、unreachable。此入口限定單一校期；unreachable 為空，沒有跨校 wildcard 或部分可達結果。

- 標準 query 為 pageSize、pageToken、filter、returnPartialSuccess。0／未填 pageSize 用明示設定預設值，超過最大值截至最大值；負數、溢位、重複參數與未知參數（含 orderBy、actor、name override）拒絕。
- filter 支援空值或 `done=true`／`done=false`，等號周圍空白可接受。done 依作業終態判定：Completed 與 Failed 均為 true；不是逐筆成功數。其他運算式拒絕。returnPartialSuccess=false／未填為一般查詢；true 依標準回 UNIMPLEMENTED，不略過損毀紀錄。
- 依不可變的 createTime 降序，再以 operation name ordinal 降序排序；SQL 對 OperationId 使用 BIN2，等時間仍有唯一順序。第一頁捕捉首筆上界，續頁只取不大於上界且嚴格小於前頁末筆的項目。
- pageToken 使用既有 AES-GCM codec，綁用途版本、受驗證 issuer／subject／user key、精確 parent、正規化 filter 與期限政策。只允許 pageSize 改變；每次重新驗權，不能持 token 跨帳號或校期。續頁保留原到期時間，不滑動展延；讀取期間到期也拒絕。
- 這是可重現排序與導航邊界，**不是跨頁凍結的完整資料快照**。各頁顯示當次進度；篩選相符狀態可能變更。新的排序鍵大於首頁上界者不加入續頁；若資料庫時鐘回撥或外部調整歷史建立時間，不能據此宣稱絕對固定成員。重新從第一頁查詢取得目前集合。
- 同一 Serializable 交易持有既有校期讀鎖，取得至多 pageSize+1 筆，包含下一頁探查筆；每筆重用完整帳本驗證。任一受查筆損毀回 DATA_UNAVAILABLE，不略過、不修補、不推進。查詢範圍外的帳本不宣稱已驗證。
- 回傳前再次驗權；有權但不存在的校期回 404，存在但無符合條件作業回空清單。後續頁因狀態改變而無符合項目亦可為空。查詢、逾時與取消不產生任何寫入。

## DI 與驗證邊界

`VerificationBatch:Mode=Enabled` 與正整數 MaximumItems，加既有 VerificationPersistence:IsolatedSql、guarded connection／machine／正值 IdempotencyRetentionSeconds，接合 SqlBatchRespondRepository。未設定時拒絕為 PERSISTENCE_UNAVAILABLE。MaximumItems／保留期限沿用 repository admission policy 契約；Get 不套用新上限或變更既有保留時間。測試的 10／300 秒僅 fixture 設定，非正式業務值。HTTP admission 另需有效 VerificationBatchExecution 設定及目前主體 resolver；未啟用回 BATCH_EXECUTION_UNAVAILABLE，不建立待辦。

List 另需既有 VerificationLists 的明示預設／最大頁數、token lifetime 與 256-bit key；缺少分頁設定回 BATCH_OPERATION_LIST_UNAVAILABLE。容器 adapter 與正式部署邊界不變。

[OpenAPI](batch-operation.openapi.json) 記錄本輪入口與標準形狀。一般 HTTP 測試使用現有 synthetic identity、grant／repository fixture；SQL 測試使用真實容器、實際 DI／Application／SQL、synthetic 身分與 grant。正式 IdentityServer／授權來源尚未驗證；同測試程序內的 host 停止／重啟驗證見執行契約，不等同 HTTP host OS kill；[真實子程序恢復](batch-process-recovery.md) 證據仍屬隔離範圍。資料庫 schema v9 未改。
