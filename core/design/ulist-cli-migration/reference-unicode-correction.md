# 參照字典匯出編碼更正

I9發現Python `pymssql`直接讀取Big5 `varchar`字典文字時，回傳文字可能已經錯誤解碼。原始Excel與正式資料庫沒有因此被修改；受影響的是匯出後用於容器初始化的私有fixture。

## 影響與歷史證據

- I6、I7、I8的`import-references-114.json`包含錯誤解碼的CITY名稱。高教校區依縣市中文名稱查碼，因此這些回放不能證明高教校區的COUNTY_ID正確。原紀錄只核對部分教師、學制與issue欄位，沒有宣稱校區逐欄等價；現在明示補列這項fixture限制。
- I9最初的`material-references-i9.json`也有相同問題，初始化後的逐欄回讀即失敗，未當作驗收成功。後續改用`material-references-unicode-i9.json`。
- I9中間版本`material-full-i9-scoped.json`雖已通過教師查詢21個業務欄位與原SQL的比對，但仍使用舊CITY fixture，不能作為校區縣市代碼的最終證據。

保留歷史JSON、hash及失敗紀錄，不改寫舊檔使其看似當時已通過。既有教師專長比較證據不包含校區縣市代碼，不擴張其結論。

## 修正與驗證方法

[匯入參照collector](../../../docker/ulist-import-mssql/reference_snapshot.py)與[教師查詢參照collector](../../../docker/ulist-import-mssql/material_reference_snapshot.py)在SQL Server端將文字轉為足夠容量的nvarchar，再交給Python。collector只使用固定SELECT；不使用Python猜測亂碼還原，也不執行正式資料庫寫入。

新容器初始化後，以同樣Unicode轉換回讀字典全部值並核對重複次數。完整import再直接讀標準Excel：高教依已核對的CITY名稱取得首筆代碼，技專取來源縣市代碼，逐一比較本批寫入校區的COUNTY_ID。教師查詢驗收另比對原SQL的21個業務欄位及排序。容器測畢確認移除後才產生Passed報告。

I9最終證據及私有產物hash由[實作進度](implementation-progress.md)與當批證據摘要記錄。此更正不等於完成所有匯入欄位或書冊的等價驗收。
