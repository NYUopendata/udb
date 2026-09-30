# Test Design: STAT_SYSTEM_REGISTRATION_RATE_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-02

## Unit Tests (`StatSystemRegistrationRateStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_system_registration_rate_raw_aliases` | raw `學12-2` aliases and newline headers map to the expected field set |
| `Apply_business_rules_keeps_all_rows_rounds_to_4_decimals_and_defaults_website` | no Published filter, 4-decimal rounding, `WEB_SITE='-'`, single-quote escaping |
| `Prepare_write_projects_system_registration_columns_and_defaults` | write plan matches target columns and audit defaults |
| `Data_model_member_names_match_target_columns` | data model constructor members stay aligned with target DDL |
| `Data_table_uses_target_table_column_shape` | bulk `DataTable` schema matches `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` |
| `Json_persistence_writes_artifact_without_database_side_effects` | JSON target emits artifact only |
| `Sql_persistence_allocates_keys_bulk_inserts_and_commits` | MSSQL target allocates `SEQ_RPT` keys, bulk inserts, and commits |

## Integration Tests (`StatSystemRegistrationRateStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_raw_header_block_without_mutating_data_rows` | raw workbook title/unit/header block can be read directly |
| `Read_accepts_python_normalized_flat_headers` | normalized workbook can be ingested as the SOP primary path |

## Functional Tests (`StatSystemRegistrationRateStatisticsCommandTests.cs`, `StatSystemRegistrationRateStatisticsImporterFunctionalTests.cs`)

| Test | Behavior |
| --- | --- |
| `Invalid_university_lookup_mode_returns_structured_failure` | invalid `--university-lookup` returns structured failure |
| `Dry_run_rejects_mssql_target_to_prevent_database_side_effects` | `--dry-run` plus `--target mssql` is rejected |
| `Json_target_without_output_returns_structured_failure` | JSON target requires `--output` |
| `Import_raw_header_block_keeps_all_rows_and_defaults_website` | raw rows do not silently disappear; website defaults to `-` |
| `Import_missing_required_header_halts_before_prepare_write` | header omissions fail before persistence |

## Python normalization tests (`test_normalize_student_excel.py`)

| Test | Behavior |
| --- | --- |
| `test_gwt_stat_system_registration_rate_sheet_is_flattened_from_raw_header_block` | exact real-workbook title/unit/header block flattens to the canonical normalized shape |

## Acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Python normalization test | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -k stat_system_registration_rate` | `學12-2` normalization test passes |
| Focused unit tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --filter FullyQualifiedName~StatSystemRegistrationRateStatisticsTests --verbosity quiet` | `7` tests |
| Focused integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-build --filter FullyQualifiedName~StatSystemRegistrationRateStatistics --verbosity quiet` | `2` tests |
| Focused functional tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-build --filter StatSystemRegistrationRateStatistics --verbosity quiet` | `5` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | build passes |
| Real workbook normalization | `/tmp/ipweb-stat-system-reg-rate-real/*.normalized.xlsx` | `dataRowCount=720`, `dataChecksum=08c425c2aceefc68dc7e28cc69eb82358c94cf94297ebd24ae7c071291495a73` |
| Real workbook JSON replay | `/tmp/ipweb-stat-system-reg-rate-real/import-outcome.json` + `/tmp/ipweb-stat-system-reg-rate-real/json-outcome.json` | `720 -> 720`, `issues=0`, no DB side effects |
| Bootstrap DB render | `/tmp/ipweb-stat-system-reg-rate-bootstrap/render-result.json` | `database=IPWEB_STAT_SYSTEM_REG_RATE_IT`, `selected_row_count=147`, `universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-system-reg-rate-real/mssql-outcome.json` + `/tmp/ipweb-stat-system-reg-rate-bootstrap/mssql-summary.txt` | `720` committed rows, `RPT_SEQ=0..719`, `SEQ_RPT=720` |
| Shared-bootstrap write-plan / DB parity | `/tmp/ipweb-stat-system-reg-rate-real/json-outcome.json` vs `/tmp/ipweb-stat-system-reg-rate-bootstrap/db-rows.psv` | ordered parity passed across all persisted business columns |

## Key boundary conditions

1. `學12-2` 沒有 Published 欄；任何留下的 published gate 都會造成 `preparedRowCount=0`。
2. raw title/unit rows必須對齊 real merged-cell materialization width `8`。
3. `REGISTER_PERCENT` 必須保留 legacy 4-decimal rounding。
4. `WEB_SITE` 必須固定為 `"-"`，不可要求 source 欄位。
5. `FEATURES` 與 `WEB_SITE` 在 bulk `DataTable` 中必須是 required/non-null，對齊 target DDL。
