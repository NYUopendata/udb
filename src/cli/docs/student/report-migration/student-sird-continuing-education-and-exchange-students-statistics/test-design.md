# Test Design — SirdContinuingEducationAndExchangeStudentsStatistics

## Python normalization

1. **GWT** HEDB `學8(上下)` note + title + grouped headers workbook，**when** 套 `student-sird-continuing-education-and-exchange-students-statistics-hedb` mapping，**then** 產出 17 欄 canonical workbook，且保留 `學制代碼 -> 學制名稱 -> 單位類別`。
2. **GWT** TVEDB `學5` flat-header workbook，**when** 套 `student-sird-continuing-education-and-exchange-students-statistics-tvedb` mapping，**then** alias header 會被 canonicalize，且 blank `學制代碼` / `單位類別` 必須 append 在輸出尾端，不能讓 `女` 欄 left-shift。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `學院` / `單位代碼(統計處)` / `學制班別`。
2. **GWT** `ExchangeCategory`，**then** 可同時 parse HEDB code `001..010` 與 TVEDB 中文名稱。
3. **GWT** `LearnChinese` 缺值，**then** persisted default 一律是 `"-"`。
4. **GWT** data model/data table，**then** 欄位名稱、型別與 target DDL 對齊。
5. **GWT** JSON persistence，**then** write plan 會保留 deterministic male/female 兩筆 target rows。
6. **GWT** SQL persistence，**then** `SEQ_RPT` 配號與 `MAX(RPT_SEQ)+1` offset 都正確。

## Functional tests

1. **GWT** raw flat-header TVEDB workbook，**then** importer 會走 name lookup、展開 male/female 兩筆 rows，且 `DataSource=TVEDB`。
2. **GWT** normalized TVEDB flat workbook，**then** trailing blank `學制代碼` / `單位類別` 不會讓 `FemaleCount` 遺失。
3. **GWT** raw grouped-header HEDB workbook，**then** reader compatibility path 可攤平並優先用 `學制代碼` lookup。
4. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段 fail-stop。
5. **GWT** invalid lookup mode / dry-run target conflict / missing output，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 dual-source JSON replay，驗證：
   - HEDB `9878 -> 19756`
   - TVEDB `1826 -> 3652`
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含：
   - `SYS_B_UNIVERSITY` active rows `118`
   - `SYS_RPT_MST` active rows `2`
   - `SYS_SYSTEM_DET` HEDB code rows + TVEDB-only name rows
   - `SYS_SEQ(ID='SEQ_RPT')`
4. HEDB / TVEDB sequential MSSQL import 後驗：
   - total rows = `23408`
   - `RPT_SEQ = 0..23407`
   - `gap_count = 0`
   - `SEQ_RPT.NOW_VALUE = 23408`
   - `GROUP BY DATA_SOURCE`：HEDB `19756`、TVEDB `3652`
   - `GROUP BY DATA_SOURCE, GENDER` sums：HEDB `Male=4969`, `Female=10163`; TVEDB `Male=1215`, `Female=2507`
5. Ordered spot checks：
   - HEDB first row必須用 `RB1 -> SYSDET080004`
   - TVEDB first row必須證明 normalized workbook 的 `學制代碼` / `單位類別` 在尾端，且 DB `Female` row 仍存在
