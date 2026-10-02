# Test Design — SirdStudySituationStatistics

## Python normalization

1. **GWT** HEDB `學9(上下)` workbook，**when** 套 `student-sird-study-situation-statistics-hedb` mapping，**then** 產出 14 欄 canonical workbook，且 `sourceHeaders` 必須對齊 materialized `1 / 13 / 13` 形狀。
2. **GWT** TVEDB `學6、7、8` flat-header workbook，**when** 套 `student-sird-study-situation-statistics-tvedb` mapping，**then** `學制班別 -> 學制名稱`，且 blank `學制代碼` / `單位類別` 必須留在輸出尾端。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `單位代碼(統計處代碼)` / `學制班別` / `學分學程人次(含教育學程及一般學程)`。
2. **GWT** common gender tokens，**then** `男` / `女` / `M` / `F` 會 canonicalize 成 `Male` / `Female`。
3. **GWT** blank numeric cells，**then** parser 會寫 `0`；invalid numeric literal 則 fail-stop。
4. **GWT** blank `DepartmentId` 且 `DepartmentName` 有值，**then** parser 會沿 legacy fallback 成 `N/A`。
5. **GWT** business rules，**then** 單筆來源列會展開成 4 個 `STUDEY_KIND` rows，且保留 legacy token `Coures`。
6. **GWT** data model/data table，**then** 欄位名稱、型別與 target DDL 對齊。
7. **GWT** SQL persistence，**then** `SEQ_RPT` 配號與 `MAX(RPT_SEQ)+1` offset 都正確。

## Functional tests

1. **GWT** raw flat-header TVEDB workbook，**then** importer 會展開 4 筆 target rows，且 `DataSource=TVEDB`。
2. **GWT** raw HEDB workbook，**then** reader compatibility path 能接受 note/title/header/data 四段結構。
3. **GWT** TVEDB normalized workbook 把 optional columns 放尾端，**then** importer 仍能正確讀到 `學制名稱` / `性別` / 四個 count。
4. **GWT** HEDB `TB8 / 不分系所` 且 blank `DepartmentId`，**then** importer 仍可成功 import，且 write plan `DEPARTMENT_ID / ISCED_ID = N/A`。
5. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段 fail-stop。
6. **GWT** invalid lookup mode / dry-run target conflict / missing output，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 dual-source JSON replay，驗證：
  - HEDB `11538 -> 46152`
  - TVEDB `4473 -> 17892`
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含：
  - `SYS_B_UNIVERSITY` active rows `150`
  - `SYS_RPT_MST` active rows `2`
  - `SYS_SYSTEM_DET` HEDB code rows + TVEDB-only name rows
  - `SYS_SEQ(ID='SEQ_RPT') = 0`
4. HEDB / TVEDB sequential MSSQL import 後驗：
  - total rows = `64044`
  - `RPT_SEQ = 0..64043`
  - `SEQ_RPT.NOW_VALUE = 64044`
  - `GROUP BY DATA_SOURCE`：HEDB `46152`、TVEDB `17892`
  - `GROUP BY STUDEY_KIND`：`Interscholastic` / `Minor` / `DoubleMajor` / `Coures` 各 `16011`
  - `GROUP BY (DATA_SOURCE, STUDEY_KIND, GENDER)` 的 `SUM(COUNT)` 必須與 JSON write plan 完全一致
  - slice-specific seeds `RNB1` / `RB6` / `TB2` / `S090014..017` 與 school `1195` 都必須實際命中
