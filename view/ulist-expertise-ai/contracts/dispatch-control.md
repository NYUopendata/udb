# 共用派工停止控制（W06j）

- 同一次 RUN 執行的 worker 共用一個控制物件。停止與 HTTP 呼叫啟動使用同一同步區段；停止後不會再呼叫新的 transport。停止不可復原，物件須在所有在飛行工作收尾後才釋放。
- 單次執行器判讀到 StopDispatch 即關閉共用派工，不等 job 回傳才通知其他 worker。續跑對帳到相同條件也關閉派工；等待 Retry-After 的 worker 立即離開等待，不新增下一個 attempt。
- 停止派工不取消已啟動的 HTTP；原呼叫可繼續保存回應、Finish 及彙整。使用者取消與失鎖仍沿既有 token 處理，與 fatal 停止新派工分開。
- Started 前已停止則拒絕建立新嘗試；Started 成功後、HTTP 啟動前才停止時，保存 NotSent／DispatchStopped 收據及終態，不呼叫 transport，不當作未知呼叫。既有已登錄嘗試依原恢復規則處理。

驗證：4 項控制測試先 RED；隔離 SQL 以同 RUN 兩案驗證 fatal 時另一呼叫仍在飛行且可完成、另一 job 等待重試時立即停止，以及 Started 與送出之間停止時零 HTTP、NotSent 收據與終態一致。

尚未交付 RUN 狀態、工作集合排程、ResponsesWorkers 上限與 CLI；協調層必須把同一控制物件傳給所有執行器，並等待已送出工作收尾。本邊界不宣稱整個 RUN 協調已完成，不新增命令參數或預算機制。
