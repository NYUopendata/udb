# Test Design: STAT_FOREIGN_STUDENT_STATISTICS

Document metadata:
- Version: 1.3.0
- Last updated: 2026-10-01

## Unit Tests (`StatForeignStudentStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_grouped_current_headers` | `學3-1~4` grouped/current headers 可映射到完整 foreign field set |
| `Header_map_accepts_actual_current_headers_with_hyphenated_identity_columns` | 真實 raw current 的 `外生-計/男/女` 等欄位可映射到 legacy alias |
| `Parse_optional_percent_accepts_scientific_notation` | `7.0000000000000007E-2` 可正確解析成 `0.07` |
| `Shape_target_expands_current_student_sheet` | `學3-1~4` 1 row -> 15 rows，且 `DATA_TYPE=PERCENTAGE`、`GRADE=-` |
| `Shape_target_expands_graduate_sheet` | `學3-5` 1 row -> 8 rows，固定 `GRADE=G`、`DATA_TYPE=NATION` |
| `Shape_target_keeps_raw_grade_for_by_grade_sheet` | `學3-7` 保留 raw `GRADE` 值，如 `191`，並持久化 `ForeignTotal`(男/女) 與身份別男/女列的 SQL/Excel 對齊 |
| `Apply_business_rules_rejects_rows_when_total_does_not_match_gender_sum` | `合計 != 男 + 女` 時 fail-stop |
| `Prepare_write_projects_heip_columns_and_legacy_audit_defaults` | write plan 對齊 HEIP target schema 與 `Robot` audit defaults |
| `Data_model_member_names_match_heip_columns` | data model ctor 成員名與 HEIP table columns 一致 |
| `Data_table_uses_heip_target_column_shape` | bulk insert `DataTable` 欄位 shape 對齊 HEIP `STAT_FOREIGN_STUDENT_STATISTICS` |
| `Json_persistence_writes_artifact_without_database_side_effects` | JSON target 只落 artifact，不產生 DB side effects |
| `Sql_persistence_allocates_foreign_student_keys_bulk_inserts_and_commits` | MSSQL target 會配置 key、bulk insert 並 commit |
| `Sql_persistence_derives_rpt_seq_from_allocated_sequence_key_range` | sequential import 時 persisted `RPT_SEQ` 會延續 `SEQ_RPT` range，不會重回 0 |

## Integration Tests - Worksheet Reader (`StatForeignStudentStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_grouped_current_sheet_headers` | raw grouped `學3-1~4` 可展開成 materialized current headers |
| `Read_accepts_normalized_current_sheet_flat_headers` | normalized `學3-1~4` 可直接讀取 |
| `Read_accepts_normalized_graduate_flat_headers` | normalized `學3-5` 可直接讀取 |
| `Read_accepts_normalized_by_grade_flat_headers` | normalized `學3-7` 可直接讀取，且保留 raw grade `191` |

## Integration Tests - Importer (`StatForeignStudentStatisticsImporterIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Import_without_sheet_aggregates_supported_foreign_sheets` | 不指定 `--sheet` 時會自動聚合 `學3-1~4`、`學3-5`、`學3-7`，並一次產出單一 write plan |

## Production-equivalent acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Focused unit tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter FullyQualifiedName~StatForeignStudentStatisticsTests --verbosity quiet` | `17` tests；另5個resolver cases |
| Focused integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --filter FullyQualifiedName~StatForeignStudentStatistics --verbosity quiet` | `13` tests（reader4 + importer9）|
| Python normalization tests | `python3 -m pytest src/cli/tests/python/test_normalize_student_excel.py -k 'stat_foreign or stat_student' -q` | `2` passed |
| Bootstrap SQL syntax test | `python3 -m pytest src/cli/tests/python/test_bootstrap_acceptance_db.py -q` | foreign-student slice bootstrap render succeeds; target schema SQL includes `STAT_FOREIGN_STUDENT_STATISTICS` |
| Bootstrap render | `/tmp/ipweb-foreign-sop-20261001/render-summary.json` | `database=IPWEB_STAT_FOREIGN_STUDENT_IT`, `selected_row_count=149`, `universityKeyPrefix=UNI-` |
| Current JSON replay | `/tmp/ipweb-foreign-sop-20261001/current-json-outcome.json` | `9642 -> 144630` |
| Graduate JSON replay | `/tmp/ipweb-foreign-sop-20261001/graduate-json-outcome.json` | `6612 -> 52896` |
| By-grade JSON replay | `/tmp/ipweb-foreign-sop-20261001/by-grade-json-outcome.json` | `29124 -> 291240` |
| Sequential MSSQL replay | `/tmp/ipweb-foreign-sop-20261001/*-mssql-outcome.json` + `/tmp/ipweb-foreign-sop-20261001/mssql-seq-summary.tsv` | total `488766` rows, `RPT_SEQ=0..488765`, `SEQ_RPT.NOW_VALUE=488766` |
| Grouped parity | `/tmp/ipweb-foreign-sop-20261001/db-grouped.tsv` vs JSON write plans | 113／113 三方分組與 numeric sums PASS；[機器事實](acceptance-facts-2026-10-01.json) |

## Key boundary conditions

1. `學3-1~4` 是 grouped/current sheet，`NormalTotal` 必須保留單獨 `gender='-'` row。
2. `學3-5` 的 `合計` 只驗證，不持久化 summary row；`學3-7` 會持久化 `ForeignTotal`(男/女)，但不持久化 `gender='-'` summary row。
3. `GRADE` domain 必須同時接受 `-`、`G` 與 raw code `191`。
4. `FOREIGN_PERCENT` 必須接受 `%`、一般 decimal、scientific notation，最後寫入 2 位小數。
5. acceptance `SYS_B_UNIVERSITY.UNIVERSITY_ID` 必須維持字串型，不可把 `0001` / `1R02` 正規化成數值。
6. shared bootstrap acceptance 會真正施加 HEIP PK constraint，因此 sequential imports 必須驗證 `RPT_SEQ` continuation，而不能只驗單次 aggregate replay。

## Architecture restoration regression (2026-10-01)

- 三形式測試均先斷言 ApplyBusinessRules 的 1→1，再確認 ShapeTarget 的 1→15／8／10。
- `Rules_and_shape_preserve_optional_identity_counts`：4 cases 覆蓋整組空白、缺單一性別、缺合計、身份合計不符；錯誤在 ApplyBusinessRules 並保留來源欄列。
- `StatForeignStudentStatisticsReportMasterResolverTests`：5 cases 覆蓋唯讀 DTO、trim、查詢參數、null／空白鍵、查詢錯誤歸屬。
- importer 9 cases 覆蓋多表合併、空資料、錯誤停止、explicit sheet、fallback 與提交失敗；多表 trace 為 Apply 3→3、Shape 3→33，Commit 一次。
- architecture guards 確認已移除跨 role helper，且 resolver 不執行 Dapper SQL，建構相依為 QueryService。
- Roslyn technical guards 見 `conformance-fix/conformance-checks.json`；另核對搬移前後 SQL predicate 一致。
