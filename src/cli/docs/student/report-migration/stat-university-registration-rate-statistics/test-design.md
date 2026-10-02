# Test Design: STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-02

## Unit Tests (`StatUniversityRegistrationRateStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_university_registration_rate_raw_aliases` | raw `學12-3` aliases and newline percent headers map to the expected field set |
| `Header_map_rejects_system_registration_shape` | `學12-2` 的 `日間/進修` / `學制` headers 會被 12-3 reader fail-stop |
| `Apply_business_rules_keeps_all_rows_rounds_to_4_decimals_and_allows_nullable_fields` | no Published filter, 4-decimal rounding, nullable `FEATURES` / `FOREIGN_REGISTER_COUNT`, numeric-entity decode |
| `Prepare_write_projects_university_registration_columns_and_defaults` | write plan matches university-level target columns and audit defaults |
| `Data_model_member_names_match_target_columns` | data model constructor members stay aligned with target DDL |
| `Data_table_uses_target_table_column_shape` | bulk `DataTable` schema matches `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` and keeps nullable columns nullable |
| `Json_persistence_writes_artifact_without_database_side_effects` | JSON target emits artifact only |
| `Sql_persistence_allocates_keys_bulk_inserts_and_commits` | MSSQL target allocates `SEQ_RPT` keys, bulk inserts, and commits |

## Integration Tests (`StatUniversityRegistrationRateStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_raw_header_block_without_mutating_data_rows` | raw workbook title/unit/header block can be read directly |
| `Read_accepts_python_normalized_flat_headers` | normalized workbook can be ingested as the SOP primary path |

## Functional Tests (`StatUniversityRegistrationRateStatisticsCommandTests.cs`, `StatUniversityRegistrationRateStatisticsImporterFunctionalTests.cs`)

| Test | Behavior |
| --- | --- |
| `Invalid_university_lookup_mode_returns_structured_failure` | invalid `--university-lookup` returns structured failure |
| `Dry_run_rejects_mssql_target_to_prevent_database_side_effects` | `--dry-run` plus `--target mssql` is rejected |
| `Json_target_without_output_returns_structured_failure` | JSON target requires `--output` |
| `Import_raw_header_block_keeps_all_rows_and_preserves_nullable_fields` | raw rows do not silently disappear; nullable fields stay nullable through write plan |
| `Import_missing_required_header_halts_before_prepare_write` | header omissions fail before persistence |

## Python normalization tests (`test_normalize_student_excel.py`)

| Test | Behavior |
| --- | --- |
| `test_gwt_stat_university_registration_rate_sheet_is_flattened_from_raw_header_block` | exact real-workbook title/unit/header block flattens to the canonical normalized shape |

## Acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Python normalization test | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_university_registration_rate_sheet_is_flattened_from_raw_header_block"` | `學12-3` normalization test passes |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --filter "FullyQualifiedName~StatUniversityRegistrationRateStatistics"` | `15` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | build passes |
| Real workbook normalization | `/tmp/ipweb-stat-university-reg-rate-real/*.normalized.xlsx` | `dataRowCount=146`, `dataChecksum=17dfacc4c97c6e97063e763c657f57ce534ea2074546c54b41ce6cdf0cb62425` |
| Real workbook JSON replay | `/tmp/ipweb-stat-university-reg-rate-real/json-outcome.json` | `146 -> 146`, `issues=0`, no DB side effects |
| Bootstrap DB render | `/tmp/ipweb-stat-university-reg-rate-bootstrap/render-result.json` | `database=IPWEB_STAT_UNIVERSITY_REG_RATE_IT`, `selected_row_count=147`, `universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-university-reg-rate-real/mssql-outcome.json` + `/tmp/ipweb-stat-university-reg-rate-bootstrap/mssql-summary.txt` | `146` committed rows, `RPT_SEQ=0..145`, `SEQ_RPT=146` |
| Shared-bootstrap write-plan / DB parity | `/tmp/ipweb-stat-university-reg-rate-real/write-plan.json` vs `/tmp/ipweb-stat-university-reg-rate-bootstrap/db-rows.psv` | ordered parity passed across all persisted business columns |

## Key boundary conditions

1. `學12-3` 沒有 `日間/進修` / `學制` / `WEB_SITE` source 欄；任何殘留 12-2 semantics 都屬於 correctness bug。
2. raw title/unit rows必須對齊 real merged-cell materialization width `6`。
3. `REGISTER_PERCENT` 必須保留 4-decimal persistence parity。
4. raw `各學制招生特色說明` 與 normalized `各校招生特色說明` 必須雙向鎖定 alias。
5. `FEATURES` 與 `FOREIGN_REGISTER_COUNT` 在 bulk `DataTable` 中必須允許 `NULL`，對齊 target DDL。
