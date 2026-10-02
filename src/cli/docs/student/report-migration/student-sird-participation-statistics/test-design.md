# Test Design — SirdParticipationStatistics

## Python normalization

1. **GWT** HEDB `學19` title + grouped headers workbook，**when** 套 `student-sird-participation-statistics-hedb` mapping，**then** 產出 canonical 10 欄 normalized workbook。
2. **GWT** TVEDB `學15` flat-header workbook，**when** 套 `student-sird-participation-statistics-tvedb` mapping，**then** alias header 會被 canonicalize 成 `學校代碼` / `學制名稱`。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `學制班別` / legacy typo。
2. **GWT** business rules，**then** 會 canonicalize `學生在學情況` 並固定展開 4 rows。
3. **GWT** data model/data table，**then** 欄位名稱與 DDL 對齊。
4. **GWT** JSON / MSSQL persistence，**then** artifact / bulk insert / `RPT_SEQ` offset 正確。

## Functional tests

1. **GWT** flat-header TVEDB workbook，**then** importer 以學制名稱 lookup 並展開 4 rows。
2. **GWT** raw grouped-header HEDB workbook，**then** compatibility path 可讀並優先用 `學制代碼` lookup。
3. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段停止。
4. **GWT** invalid command options，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 JSON replay，驗證 source row counts 與 prepared row counts。
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含 `SYS_RPT_MST` 與 slice-specific `SYS_SYSTEM_DET` seeds。
4. HEDB / TVEDB sequential MSSQL import 後驗：
   - row count
   - `ITEM/ARTICLES/IN_SCHOOL` grouped sums
   - `SEQ_RPT` now_value
   - `RPT_SEQ` offset continuity
