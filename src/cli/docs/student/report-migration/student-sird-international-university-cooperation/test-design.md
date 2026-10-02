# Test Design — SirdInternationalUniversityCooperation

## Python normalization

1. **GWT** HEDB `研8` title + 2-row grouped headers workbook，**when** 套 `student-sird-international-university-cooperation-hedb` mapping，**then** 產出 9 欄 canonical workbook，且 `sourceHeaders` 必須對齊 materialized `1 / 9 / 9` 形狀。
2. **GWT** TVEDB `學11` flat-header workbook，**when** 套 `student-sird-international-university-cooperation-tvedb` mapping，**then** `學校代碼(統計處)` 與 cooperation headers 會被 canonicalize，但 data rows 不重寫。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `合作國別(地區)代碼` / cooperation count aliases。
2. **GWT** `交流計畫金額` decimal-like string，**then** parser 會先做 invariant decimal parse，再向零截斷成 `int`。
3. **GWT** business rules，**then** 單筆來源列會展開成 4 個 `ITEM_TYPE` rows。
4. **GWT** data model/data table，**then** 欄位名稱、型別與 target DDL 對齊。

## Functional tests

1. **GWT** raw flat-header TVEDB workbook，**then** importer 會展開 4 筆 target rows，且 `DataSource=TVEDB`。
2. **GWT** raw grouped-header HEDB workbook，**then** reader compatibility path 可攤平並產出 4 筆 target rows。
3. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段 fail-stop。
4. **GWT** invalid lookup mode / dry-run target conflict / missing output，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 dual-source JSON replay，驗證：
   - HEDB `1858 -> 7432`
   - TVEDB `348 -> 1392`
   - total `8824`
3. MSSQL acceptance（待完成）要驗：
   - `RPT_SEQ = 0..8823`
   - `gap_count = 0`
   - `SEQ_RPT.NOW_VALUE = 8824`
   - `GROUP BY DATA_SOURCE`：HEDB `7432`、TVEDB `1392`
   - `GROUP BY ITEM_TYPE`：每個 token 都等於對應 source row 數
