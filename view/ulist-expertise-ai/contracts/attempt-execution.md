# 單次派工（W06g）

- Application 執行器讀取請求收據與目前 RESULT，依 RUN 快照核對請求，使用目前 rowversion 登錄 Started。僅 Created 可送出；AlreadyRecorded／JobComplete 直接返回，零新增 HTTP。Start 提交不明不重送。
- 送出前再次檢查 lease，派工 token 同時連結使用者取消與失鎖。HTTP 使用凍結 timeout；此流程沒有跨 HTTP 的 SQL 交易，也不包含重試迴圈。
- 收到回應後，先將原始 body 與 metadata 寫入 `{RUN_ID:N}/{request artifact SHA256}/response.json`。路徑可由已登錄請求重建；不同嘗試的收據 hash 不同，檔案衝突不覆蓋。
- 送出後的證據保存不受原派工 token 取消影響。保存後才呼叫判讀入口，接續 Finish，最後以解析結果與來源更新 RESULT。每次 SQL 寫入仍須持有有效 lease；失鎖時保留檔案，SQL 維持原狀，交由新持鎖者對帳。
- 傳送介面意外拋錯時保守記 Unknown；回應檔案 I/O 或權限失敗時記 ArtifactPending，費用不補造、不重送。若此時連 SQL 都不可用，保留 Started 與已落盤證據，不宣稱已成功記終態。錯誤只回固定訊息，不附原始路徑／網路例外。
- 分類／備註解析成功或拒答時才帶入相應結果；無法解析時只完成 ATTEMPT，不捏造模型答案。彙整衝突不覆寫，不重發 HTTP，保留已完成嘗試及收據供後續恢復。

驗證：14 項派工控制測試先 RED；SQL 案例使用真實 lease、attempt／result／artifact store 與可控 transport，核對 HTTP 發生前 Started 已可讀、同一請求再次執行零 HTTP、分類與備註彙整、取消及失鎖後保存回應。

尚未交付：RUN 排程與狀態、Retry-After 等待及有限重試、fatal 停止其他 job、新程序的收據對帳／彙整恢復、CLI。這是單次嘗試流程，不能作為 AC06／AC15 全部通過的證據。ArtifactPending 無法補回原始回應時須回報，不可推測成功或重新付費呼叫。
