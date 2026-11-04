# 提交不明隔離驗收（W06e）

- prepare、Started、Finish、RESULT四個實際交易入口，各驗三種TCP故障：COMMIT送達前切斷、SQL已回覆後丟棄回覆、丟棄回覆且原端點停止接受重連。
- 代理須辨識TM_COMMIT_XACT，不以等待時間猜邊界；驗確實切斷、僅一個COMMIT及一條產品連線。只放行至已核對marker的loopback測試庫；不記錄封包或連線字串，僅此測試連線Encrypt=Optional，產品設定不改。
- 客戶端須回報提交不明並攜帶RUN_KEY或RUN_ID＋attempt/result key；持鎖物件永久失效。不可由斷線推論未提交，也不自動再發一次寫入。
- 新連線唯讀核對實際結果：送達前無持久變更，回覆丟失時已有完整變更。prepare按RUN_KEY重入；Started已存在只回AlreadyRecorded，不允許再次派工；Finish與RESULT以原收據及相同內容重投，不新增attempt、不覆寫原成功結果。
- 這是SQL交易與收據層驗收；不代替實際HTTP送出／回應中斷、跨程序CLI恢復或Windows／正式切換驗收。

## RUN 狀態提交（W06l）

- Begin 與 Finish(Completed) 各驗上述三種真實 TCP 故障，共六個獨立案例；舊 lease 均須失效並回報攜帶 RUN_ID 的專用提交不明例外。
- 新持有者唯讀核對：Begin 送達前仍 Prepared，回覆丟失為 Running；Finish 送達前仍 Running，回覆丟失為 Completed。保留已存在的首次開始時間及已完成時間。
- 使用空集合 RUN 隔離生命週期提交，恢復後協調器完成並可重讀，零 HTTP、時間不重設；此測試不代替非空案件的成功 job 去重或 CLI 跨程序驗收。
- 暫時將專用例外改為一般例外，六個案例均須失敗；恢復產品原檔後驗收。代理仍以 TM_COMMIT_XACT 封包判定，禁止以延遲猜測提交時點。
