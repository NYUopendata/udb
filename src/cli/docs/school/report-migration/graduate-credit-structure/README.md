# 校3 畢業學分結構

目前狀態：`MIGRATION_DONE`（核准114來源、離線 CLI/SQL 範圍）。依2026-10-07使用者決議，CLI persistence 將來源 `YEAR` 原字串直接寫入正式欄位 `RPT_MST_KEY`，不查 `SYS_RPT_MST`；新隔離 SQL 雙輪、逐欄對帳及 rollback/retry 已通過，見[驗收紀錄](acceptance-2026-10-07-rptmstkey.md)。正式匯入仍維持舊程式，正式參照驗收、切換與部署不在本批範圍；Issue #327 持續追蹤該邊界。此前 `YEAR` overlay 的離線驗收保留為歷史證據，詳見[physicalProjection](physical-projection/README.md)。

適用來源：[114高教／技專平面原件](source-facts.json)，11410第三次。原件唯讀，使用 `python3 src/cli/tools/excel/normalize_excel.py --source source.xlsx --config src/cli/config/school-normalization.headers.json --out new-directory` 建立固定平面資料及完整來源ledger。舊byte-copy工具只供歷史證據重現，其manifest不再受現行CLI接受。

CLI：`graduate-credit-structure import --file normalized.xlsx --manifest manifest.json --target json --output new.json`。JSON仍需受控唯讀學校及學制參照；不配置SEQ或寫DB。

2026-10-06正式庫唯讀查核確認：第4欄為 `RPT_MST_KEY nvarchar(12)`，沒有 `YEAR`；`RPT_SEQ` 為 `IDENTITY(1,1)`。全表792,139筆（106～114學年度）均將學年度字串存於 `RPT_MST_KEY`，沒有對應 `SYS_RPT_MST` 主檔鍵值。依2026-10-07使用者決議，CLI SQL target 欄名改為 `RPT_MST_KEY`，值仍沿用來源 `YEAR` 字串，不新增主檔查詢或鍵值轉換。

新隔離 SQL 驗收已涵蓋 `RPT_MST_KEY` 正式欄名與已查核的 identity shape。驗收結果只代表核准來源的離線 CLI/SQL 範圍；未連線或寫入正式資料庫，正式參照仍使用 synthetic fixture，正式匯入仍維持舊程式。

[契約](../../../contracts/school-graduate-credit-structure.contract.yaml)定義分類、實際NoCenter條件、AREA群組及兩段序號。每次匯入保留現有資料；同來源列的各分類共用AREA_ID，排除列仍消耗原AREA配額，兩段SEQ與bulk同交易回滾。

[RED證據](behavior-red.md)、[離線驗收](acceptance-2026-10-05.md)。Expected由契約鎖定，Observed由Roslyn semantic scanner獨立產生；架構符合不取代業務與資料驗收。

共用Python依JSON宣告處理數值型 General／@ 儲存格，採已核定的有限 Excel display profile：G15 後最多兩位小數且絕對值小於 1e8，超界拒絕。文字型學分仍按 zh-TW decimal 解析；Rules 不捨入。此支援範圍僅對指定來源驗證與 NPOI 等價，見[數值修訂](numeric-amendment.md)。
