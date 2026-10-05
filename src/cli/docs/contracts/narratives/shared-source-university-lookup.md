# 共用來源學校查詢

來源修正：research commit `c3c12e38`，契約 `shared.university_lookup/3.0.0`。使用者核准同步其他CLI，匯入保留來源master key，呈現端才處理舊新校關聯。

保留既有四字元匹配、ACTIVE=Y、IS_OLD null或非Y、DISTINCT key/name及唯一候選拒絕；不改各表缺校策略、exact-ID方法、writer或pipeline架構。

BDD：Given合格來源master、When狀態為Closed／Reorganized或沒有state、Then仍回來源key。Given相同key/name重複、ThenDISTINCT無害；Given兩個不同候選、Then拒絕任取第一筆。Given短碼91／英數1R03、Then保持原格式匹配；exact-ID另循原契約。

這是對舊CURRENT資格的刻意修正，不聲稱與Legacy FirstOrDefault等價。歷史圖與驗收證據不回寫；本分支同步驗證及dirty界線見 `plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md`。
