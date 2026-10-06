# 校3 畢業學分結構

目前狀態：`CLI_PENDING`。正式匯入維持舊程式，CLI相容性問題已發佈 [Issue #327](https://github.com/NYUopendata/udb/issues/327)；正式舊程式與資料未改；CLI前置與固定輸入已依新版SOP補齊，詳細離線驗收範圍見[physicalProjection](physical-projection/README.md)。

適用來源：[114高教／技專平面原件](source-facts.json)，11410第三次。原件唯讀，使用 `python3 src/cli/tools/excel/normalize_excel.py --source source.xlsx --config src/cli/config/school-normalization.headers.json --out new-directory` 建立固定平面資料及完整來源ledger。舊byte-copy工具只供歷史證據重現，其manifest不再受現行CLI接受。

CLI：`graduate-credit-structure import --file normalized.xlsx --manifest manifest.json --target json --output new.json`。JSON仍需受控唯讀學校及學制參照；不配置SEQ或寫DB。

2026-10-06正式庫唯讀查核確認：第4欄為 `RPT_MST_KEY nvarchar(12)`，沒有 `YEAR`；`RPT_SEQ` 為 `IDENTITY(1,1)`。全表792,139筆（106～114學年度）均將學年度存於 `RPT_MST_KEY`，無主檔鍵值匹配。舊程式以欄位順序寫入，與此既有存法一致。

新CLI仍要求 `YEAR` 欄名，會在序號配置前拒絕正式表。既有 `--target mssql` 驗收僅涵蓋 `YEAR` 離線測試結構，不能替代正式相容性驗收。後續契約、欄位映射及重驗由Issue追蹤，未授權自動改成報表主檔鍵值。

[契約](../../../contracts/school-graduate-credit-structure.contract.yaml)定義分類、實際NoCenter條件、AREA群組及兩段序號。每次匯入保留現有資料；同來源列的各分類共用AREA_ID，排除列仍消耗原AREA配額，兩段SEQ與bulk同交易回滾。

[RED證據](behavior-red.md)、[離線驗收](acceptance-2026-10-05.md)。Expected由契約鎖定，Observed由Roslyn semantic scanner獨立產生；架構符合不取代業務與資料驗收。

共用Python依JSON宣告處理數值型 General／@ 儲存格，採已核定的有限 Excel display profile：G15 後最多兩位小數且絕對值小於 1e8，超界拒絕。文字型學分仍按 zh-TW decimal 解析；Rules 不捨入。此支援範圍僅對指定來源驗證與 NPOI 等價，見[數值修訂](numeric-amendment.md)。
