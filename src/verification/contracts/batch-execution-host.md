# WI-09 批次受理與可恢復執行 host

本輪串接 [既有受理帳本](batch-respond-journal-sql.md)、[逐筆執行](batch-execution-coordination.md) 與 [Operation HTTP](batch-operation-http.md)。只處理本功能已受理的 BatchRespond；不引入範圍外 legacy 排程、任意 SQL 工作或新的登入系統。資料庫仍限 guarded isolated SQL。

## 受理與責任

POST `/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks:batchRespond`。body 為 requests 陣列與可選 requestId；逐筆欄位 name、etag、dataRevision、comment、可選 requestId。parent 只從路由取得，actor 只取現有 bearer／active-session 驗證後的身分；body 不能提升權限或替換 parent，不接受 query override。

目前校期 BatchRespondReportChecks 權限只允許唯一學校對應的 School。結構錯誤、空清單、重複或跨校 name、無效批次 requestId 在受理前拒絕。etag／dataRevision／comment 等逐筆業務錯誤保留至執行時回報，支援部分成功；缺少 comment 正規化為空字串。JSON 無法解析或 UUID 格式不能解析時為整體請求錯誤。

受理交易保存 header 與所有 Pending 項目，再回 HTTP 200 官方 Operation。200 表示受理或取得既有作業，不表示檢核完成。新受理的回應是提交時 Pending 快照，即使 host 已開始執行；重送則讀取既有帳本。相同批次 requestId 的重送不另建作業、不重做終態。若只重試失敗項目，須使用新的批次 requestId 與目前逐筆版本。

host 直接掃描持久帳本，無記憶體佇列交接空窗；HTTP request cancellation 不傳給已保存工作的後續執行。若提交結果未知，呼叫方以原 requestId 重送對帳，不據此宣稱未受理。Get／List 仍只讀，沒有推進工作的副作用。

## 啟用與身分

除既有 VerificationBatch 與 VerificationPersistence 設定，須明示：

- `VerificationBatchExecution:Mode=Enabled`。
- 正值 `MaximumOperationsPerScan` 與 `PollIntervalMilliseconds`。測試值僅 fixture，不是正式容量承諾。
- DI 註冊可信 `IBatchActorResolver`，依已保存 issuer／subject 解析目前 actor。沒有預設放行 adapter；缺少 adapter 或有效 storage／admission 設定，host 啟動失敗。

預設 Unconfigured 不啟動背景掃描，POST 回 503 BATCH_EXECUTION_UNAVAILABLE，不建立無執行責任的待辦；既有只讀 Get／List 可繼續使用。正式來源 adapter 仍待交付與驗證。

resolver 不能保存或重播 bearer／auth_ver，不能把舊 LegacyUserKey 當作目前映射。回傳主體必須與原 issuer／subject 完全相同且目前 key 非空；可接受同一主體重新對應的新 key。Inactive、Unavailable、主體不符或無效 key 都保留 Pending，下一輪重新確認。接著 Application 再驗原主體、目前校期與每筆資源權限；逐筆交易仍檢查期程、ETag、資料版本、核章鎖定等既有規則。

## 掃描、恢復與失敗

掃描依 PeriodId／SchoolId／OperationId 的 BIN2 升序，使用內部 raw cursor 與明示上限。只找 Running 作業中至少一筆 Pending 的候選。候選搜尋不構成執行授權；讀取器釋放後，逐作業取得 Serializable 校期讀鎖並驗證完整帳本。只有驗證通過才交給執行服務。

同一校期的所有受理／逐筆提交使用排他鎖。重啟掃描的完整帳本驗證會等待舊交易結束，重新取得持久結果；執行前再讀、逐筆再比 revision。不使用已過期／缺少的單筆 receipt 推論回滾。成功／失敗終態不重做；持久 Running 保持未知，不重設 Pending，不接管。若另有 Pending，可依既有協調服務處理它；仍有 Running 時整批不宣稱完成。

損毀候選不執行、不修補，記錄安全分類，游標越過該 raw key；來源暫時不可讀則保留原游標稍後再試。掃描尾端回到起點。每個候選使用獨立 async DI scope，工作與延遲都由 host await，停止時傳入 stopping token。沒有 fire-and-forget 工作。例外不直接製造逐筆失敗；再次探索前重新驗證持久帳本。多個 host 可同時發現候選，既有 SQL 校期排他鎖、revision 與終態規則防止重複副作用。

拒絕、身分暫時無法確認或損毀紀錄可能持續待處理；本輪未新增人工對帳／告警 UI、容量 SLO 或保留清除排程。日誌只記結果分類與數量，不記 token、原始例外、comment 或完整 actor。

## 驗證範圍

一般 HTTP 測試使用 synthetic 身分與替身來源。SQL 測試使用實際產品 Program／DI／HTTP／Application／guarded SQL，身分解析與 grant 仍為 synthetic：涵蓋受理、重送、第 4 筆儲存失敗後 9 成功 1 失敗、失敗筆另批補做、兩 host 競爭、持久 Running、損毀候選及有界掃描。

WI-09-0010 的 host 恢復測試在實際首筆提交後暫停 runner 回傳，停止並釋放 WebApplicationFactory，再建立新 host；中間執行真實撤回，並改變逐筆／校期權限、期程或主體映射。這是同測試程序內的 host 生命週期恢復，**不是 HTTP host 的 OS kill**。先前 [子程序恢復](batch-process-recovery.md) 證據仍獨立保留；不宣稱已完成網路 COMMIT ack 丟失故障注入。

WI-09-0011 另以獨立子程序與真實 Kestrel loopback HTTP 驗證 OS kill／重啟，涵蓋受理已提交但尚無 HTTP 回應、未提交逐筆寫入與部分／最終提交等邊界；詳見 [HTTP host 跨程序恢復](batch-http-process-recovery.md)。前輪同程序證據的範圍不變。

正式 IdentityServer／actor resolver／授權來源、核章後完整整合、實際業務驗收與獨立複核仍 NOT_RUN。WI-09 保持 PARTIAL，不以隔離測試取代正式驗收。schema v9 不變，現行資料庫未存取。

host 的 scope 與等待方式依 [.NET scoped background service](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service) 及 [Worker services](https://learn.microsoft.com/en-us/dotnet/core/extensions/workers)；相關標準只支持實作方式，不構成業務驗收。
