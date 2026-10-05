# 校3 畢業學分結構

適用來源：[114高教／技專平面原件](source-facts.json)，11410第三次。原件唯讀，使用 `python3 src/cli/tools/excel/normalize_graduate_credit_structure.py source.xlsx copy.xlsx manifest.json` 建立byte-copy與雙SHA。

CLI：`graduate-credit-structure import --file copy.xlsx --manifest manifest.json --target json --output new.json`。JSON仍需受控唯讀學校及學制參照；不配置SEQ或寫DB。

`--target mssql` 僅用於核准環境。校3歷史ERD第4欄為RPT_MST_KEY，而legacy writer明確寫YEAR，本次限定YEAR nvarchar(12)離線overlay。沒有推定年度轉報期規則；正式schema衝突仍未解決。writer精確核對20欄及identity後才配置序號。

[契約](../../../contracts/school-graduate-credit-structure.contract.yaml)定義分類、實際NoCenter條件、AREA群組及兩段序號。每次匯入保留現有資料；同來源列的各分類共用AREA_ID，排除列仍消耗原AREA配額，兩段SEQ與bulk同交易回滾。

[RED證據](behavior-red.md)、[離線驗收](acceptance-2026-10-05.md)。Expected由契約鎖定，Observed由Roslyn semantic scanner獨立產生；架構符合不取代業務與資料驗收。

數值型 General／@ 儲存格採已核定的有限 Excel display profile：G15 後最多兩位小數且絕對值小於 1e8，超界拒絕。文字型學分仍按 zh-TW decimal 解析；Rules 不捨入。此支援範圍僅對指定來源驗證與 NPOI 等價，見[數值修訂](numeric-amendment.md)。
