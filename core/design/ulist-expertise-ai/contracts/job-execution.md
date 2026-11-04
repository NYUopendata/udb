# 單一 job 的有限重試（W06i）

- 接受凍結 RUN 下的一個分類或逐選項備註 job。已完成結果直接返回，零新增 HTTP；其他 job 先按 attempt 順序對帳，再決定下一步。請求內容仍由單次執行器依快照驗證，方法、模型及 MaxAttempts 不採用新的部署設定。
- 每次送出都建立獨立請求收據及下一個 ATTEMPT；上限跨續跑保留，不因新持鎖者或再次呼叫而重設。提交不明、同 owner 執行中及並行衝突交回對帳，不以新的 attempt 繞過。
- RetryableFailure 只有在判讀提供 RetryNotBefore 且尚未達上限時繼續；依原 CompletedAt／Retry-After 實際等待。等待不持 SQL 交易，取消或失鎖停止等待，尚未到期不登錄下一次嘗試。超長延遲分段等待，不提前送出。
- fatal／設定錯誤回傳 StopDispatch；拒答與無效答案不重送。ArtifactPending 回傳 EvidenceRequired；Unknown 預設也不重送。
- Unknown 的例外重試須提供精確 attempt、非空原因及可能重複費用確認，並保存於下一份請求收據。確認只適用該 attempt；重試後又 Unknown 時不得沿用確認連續送出。缺原因或確認拒絕，已達上限仍不送出。
- 成功的分類及備註由既有執行器完成彙整；達重試上限或無有效重試期限時保留原終態，不捏造成功或補零費用。

驗證：10 項初始 SQL 案例先 RED；另驗兩種不完整確認及備註 job。實際量測 HTTP 送出時間不早於原期限，驗等待取消零新增 attempt、新 owner 沿用原期限、續跑不重設上限、已保存成功先恢復及已完成 job 零新增 HTTP。

尚未交付 RUN 層狀態／排程、Responses 並行、fatal 停止其他 job 與在飛行者收尾、CLI 及跨程序演練；StopDispatch 在本邊界是回傳訊號，不能當成全 RUN 已停止的證據。費率來源仍待設定，本流程不新增自動預算停止或命令參數。
