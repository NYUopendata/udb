# Shared SYS_SEQ allocation

Version: 1.0.0. Status: implemented.

`ISysSequenceService.GetsysKey` 的現行 API、SQL CAST 與呼叫端均使用 Int32；SYS_SEQ.NOW_VALUE 的實體欄位仍為 bigint，本修正不擴張可配置範圍，也不遷移 schema。負 count 在 SQL 前拒絕；sequence 不存在或目前值為負即拒絕，包含 count=0。零筆合法請求回傳空陣列且不 UPDATE。

在配置陣列或更新 SYS_SEQ 前，以 checked Int32 加法確認整批末值。超界拋出 OverflowException，不產生繞回負值的 key；最大合法值 2147483647 的 key 是 `00007FFFFFFF`。超出 CAST 範圍的既有 bigint 保持 SQL 拒絕，不變更成長整數路徑。鎖定、參數化與呼叫端 transaction 維持既有行為。

SQL 回歸測試明示 opt-in local master，使用自行建立且僅清除自行擁有的 GUID 資料庫。測試 schema 取 documented ERD 的穩定 DDL，不依賴工作紀錄、日期命名 replay 或先前驗收資料。
