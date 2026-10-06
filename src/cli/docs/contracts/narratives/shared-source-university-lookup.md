# 共用來源學校查詢

來源修正：research commit `c3c12e38`，契約 `shared.university_lookup/3.0.0`。使用者核准同步其他CLI，匯入保留來源master key，呈現端才處理舊新校關聯。

保留既有四字元匹配、ACTIVE=Y、IS_OLD null或非Y、DISTINCT key/name及唯一候選拒絕；不改各表缺校策略、exact-ID方法、writer或pipeline架構。

BDD：Given合格來源master、When狀態為Closed／Reorganized或沒有state、Then仍回來源key。Given相同key/name重複、ThenDISTINCT無害；Given兩個不同候選、Then拒絕任取第一筆。Given短碼91／英數1R03、Then保持原格式匹配；exact-ID另循原契約。

這是對舊CURRENT資格的刻意修正，不聲稱與Legacy FirstOrDefault等價。歷史圖與驗收證據不回寫；本分支同步驗證及dirty界線見 `plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md`。

## Snapshot oracle 候選比較修正（2026-10-06）

使用者核准 PR #325 剩餘 review 的修正：Python snapshot oracle 對已投影的學校代碼、key、名稱先去除頭尾空白，再以不區分大小寫的比較鍵分組與去重。輸出代碼使用去空白後的大寫值；輸出 key 使用首個等價候選的原始大小寫並去除頭尾空白。不改資料中的內部空白，NULL 與空字串在候選比較時仍不同。只有正規化後完全等價的 key/name 才合併；真正不同的候選仍拒絕，並非衝突時任取第一筆。

本次限定 `acceptance_db/current_university.py`，ACTIVE／IS_OLD 資格、runtime SQL、四碼投影與 exact-ID 方法保持不變。原始 snapshot 保留所有原值。頭尾空白正規化是此次明示的 oracle 規則，不宣稱 SQL Server 原始字串比較本來就忽略前導空白，也不宣稱 Python 大寫轉換涵蓋 SQL collation 的所有 Unicode／重音規則。

測試計畫：先在既有 `test_current_university_reference.py` 重現大小寫、頭尾空白導致假歧義及 key 未 trim，再驗證 code 合併、key/name 等價、回傳原大小寫、真正異鍵／異名拒絕、內部空白與 NULL 不被合併，以及 snapshot 原值不變；既有 inactive／old 與四碼／英數案例繼續通過。
