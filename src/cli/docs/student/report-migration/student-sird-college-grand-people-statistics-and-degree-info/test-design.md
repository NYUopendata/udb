# Test Design — SirdCollegeGrandPeopleStatisticsAndDegreeInfo

## Python normalization

1. **GWT** HEDB `學20-2(含停辦)` note + title + grouped headers workbook，**when** 套 `student-sird-college-grand-people-statistics-and-degree-info-hedb` mapping，**then** 產出 canonical 17 欄 normalized workbook。
2. **GWT** TVEDB `學2-3(大漢也要匯)` flat-header workbook，**when** 套 `student-sird-college-grand-people-statistics-and-degree-info-tvedb` mapping，**then** alias header 會被 canonicalize 成 `學校代碼` / `單位代碼` / `學制名稱` / `畢業總人數男` / `畢業總人數女`。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `單位代碼(統計處)` / `學制班別` / `畢業生數-男` / `畢業生數-女`。
2. **GWT** business rules，**then** blank `學籍分組` / degree 欄位會 fallback `"-"`，而 `DEGREE_ENGLISH_SHORT_NAME` 會先移除空白。
3. **GWT** data model/data table，**then** 欄位名稱與 DDL 對齊。
4. **GWT** JSON / MSSQL persistence，**then** artifact / bulk insert / `RPT_SEQ` offset 正確。

## Functional tests

1. **GWT** flat-header TVEDB workbook，**then** importer 以學制名稱 lookup 並 canonicalize blank group + short name。
2. **GWT** raw grouped-header HEDB workbook，**then** compatibility path 可讀並優先用 `學制代碼` lookup。
3. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段停止。
4. **GWT** invalid command options，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 JSON replay，驗證 source row counts 與 prepared row counts。
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含 `SYS_B_UNIVERSITY`、slice-specific `SYS_SYSTEM_DET`、以及 target table。
4. HEDB / TVEDB sequential MSSQL import 後驗：
   - total row count = `5720 + 3381 = 9101`
   - `GROUP BY DATA_SOURCE` row counts
   - `RPT_SEQ` offset continuity
   - `GRADUATION_MALE_COUNT + GRADUATION_FEMALE_COUNT` 對應 raw source `小計`
   - short-name spot checks（移除空白）
