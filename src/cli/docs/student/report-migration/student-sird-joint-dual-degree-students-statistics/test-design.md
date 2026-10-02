# Test Design — SirdJointDualDegreeStudentsStatistics

## Python normalization

1. **GWT** HEDB `學6(上下)` note + merged-title + 3-row grouped headers workbook，**when** 套 `student-sird-joint-dual-degree-students-statistics-hedb` mapping，**then** 產出 23 欄 canonical workbook，且 `sourceHeaders` 必須對齊 merged-cell materialization 後的 `1 / 22 / 23 / 23 / 23` 形狀。
2. **GWT** TVEDB `學9、10` flat-header workbook，**when** 套 `student-sird-joint-dual-degree-students-statistics-tvedb` mapping，**then** alias header 會被 canonicalize，但資料列仍保留 raw `國別名稱 -> 國別代碼` 順序。
3. **GWT** TVEDB raw source沒有 `學制代碼` / `單位類別`，**when** 產出 normalized workbook，**then** 兩個 blank canonical 欄位必須 append 在尾端，不能讓後續 numeric 欄位 left-shift。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `學院` / `單位代碼(統計處)` / `學制班別` / `合作學校中文名稱`。
2. **GWT** degree parser，**then** 可同時 parse HEDB code `1..8` 與 TVEDB 中文名稱，unknown value 會 hard-fail。
3. **GWT** blank `DepartmentId` 且 `DepartmentName` 有值，**then** parser 會沿 legacy fallback 成 `N/A`。
4. **GWT** blank `CooperationName` / blank `CooperationEnglishName`，**then** parser 會沿 legacy fallback 成 `無` / `N/A`。
5. **GWT** data model/data table，**then** 欄位名稱、型別與 target DDL 對齊。
6. **GWT** JSON persistence，**then** write plan 會保留 deterministic male/female 兩筆 target rows。
7. **GWT** SQL persistence，**then** `SEQ_RPT` 配號與 `MAX(RPT_SEQ)+1` offset 都正確。

## Functional tests

1. **GWT** raw flat-header TVEDB workbook，**then** importer 會走 name lookup、展開 male/female 兩筆 rows，且 `DataSource=TVEDB`。
2. **GWT** raw grouped-header HEDB workbook，**then** reader compatibility path 可攤平並優先用 `學制代碼` lookup。
3. **GWT** HEDB `TB8 / 不分系所` 且 blank `DepartmentId`，**then** importer 仍可成功 import，且 write plan `DEPARTMENT_ID / ISCED_ID / EXTERNAL_DEPARTMENT_ID = N/A`。
4. **GWT** HEDB blank `CooperationName` 但 `CooperationEnglishName` 有值，**then** importer 仍可成功 import，且 write plan `CooperationName = 無`。
5. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段 fail-stop。
6. **GWT** invalid lookup mode / dry-run target conflict / missing output，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 dual-source JSON replay，驗證：
   - HEDB `3535 -> 7070`
   - TVEDB `912 -> 1824`
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含：
   - `SYS_B_UNIVERSITY` active rows `149`
   - `SYS_RPT_MST` active rows `2`
   - `SYS_SYSTEM_DET` HEDB code rows + TVEDB-only name rows
   - `SYS_SEQ(ID='SEQ_RPT') = 0`
4. HEDB / TVEDB sequential MSSQL import 後驗：
   - total rows = `8894`
   - `RPT_SEQ = 0..8893`
   - `gap_count = 0`
   - `SEQ_RPT.NOW_VALUE = 8894`
   - `GROUP BY DATA_SOURCE`：HEDB `7070`、TVEDB `1824`
   - `GROUP BY DATA_SOURCE, GENDER`：HEDB `Male=3535`, `Female=3535`; TVEDB `Male=912`, `Female=912`
   - `invalid_degree_count = 0`
   - `department_mismatch_count = 0`
   - `DEPARTMENT_ID='N/A'` rows = `636`
   - `COOPERATION_NAME='無'` rows = `90`
5. Ordered spot checks：
   - HEDB first row必須維持 code-first lookup，`RPT_SEQ=0` 為 `SYSDET090002 / 東國大學 / AREA=15 / DEGREE=3`
   - HEDB fallback row必須證明 blank `DepartmentId` 寫成 `N/A`
   - HEDB fallback row必須證明 blank `CooperationName` 寫成 `無`
   - TVEDB first row必須證明 `RPT_SEQ` offset 接續 `7070`，且 name-only lookup resolve 成 `SYSDET090009`
