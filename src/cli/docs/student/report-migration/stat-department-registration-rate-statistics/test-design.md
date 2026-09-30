# Test Design: STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS

Document metadata:
- Version: 0.2.0
- Status: implemented
- Last updated: 2026-06-02

## Unit Tests (`StatDepartmentRegistrationRateStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_registration_rate_raw_aliases` | raw `學12-1` aliases and newline headers map to the expected field set |
| `Apply_business_rules_filters_unpublished_rows_rounds_percent_and_preserves_named_entities` | `Published != 1` skip、2-decimal rounding、`&reg;` preservation、single-quote escaping |
| `Prepare_write_projects_department_registration_columns_and_defaults` | write plan matches target columns and audit defaults |
| `Data_model_member_names_match_target_columns` | data model constructor members stay aligned with target DDL |
| `Data_table_uses_target_column_shape` | bulk `DataTable` schema matches `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` |
| `Json_persistence_writes_artifact_without_database_side_effects` | JSON target emits artifact only |
| `Sql_persistence_allocates_keys_bulk_inserts_and_commits` | MSSQL target allocates `SEQ_RPT` keys, bulk inserts, and commits |

## Integration Tests (`StatDepartmentRegistrationRateStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_raw_header_block_with_line_break_aliases` | raw workbook title/unit/header block can be read directly |
| `Read_accepts_python_normalized_flat_headers_for_registration_rate_slice` | normalized workbook can be ingested as the SOP primary path |

## Functional Tests (`StatDepartmentRegistrationRateStatisticsCommandTests.cs`, `StatDepartmentRegistrationRateStatisticsImporterFunctionalTests.cs`)

| Test | Behavior |
| --- | --- |
| `Run_returns_structured_failure_for_invalid_university_lookup_mode` | invalid `--university-lookup` returns structured failure |
| `Run_returns_structured_failure_for_dry_run_target_conflict` | `--dry-run` plus `--target mssql` is rejected |
| `Run_returns_structured_failure_when_json_output_path_is_missing` | JSON target requires `--output` |
| `Import_skips_unpublished_rows_before_numeric_parsing` | unpublished rows never reach numeric parsing |
| `Import_fails_when_required_headers_are_missing` | header omissions fail before persistence |

## Python normalization tests (`test_normalize_student_excel.py`)

| Test | Behavior |
| --- | --- |
| `test_gwt_stat_department_registration_rate_sheet_is_flattened_from_raw_header_block` | exact real-workbook title/unit/header block flattens to the canonical normalized shape |

## JSON acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Python normalization test | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -v` | `學12-1` normalization test passes |
| Focused unit tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter FullyQualifiedName~StatDepartmentRegistrationRateStatisticsTests --verbosity quiet` | `7` tests |
| Focused integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --filter FullyQualifiedName~StatDepartmentRegistrationRateStatistics --verbosity quiet` | `2` tests |
| Focused functional tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter StatDepartmentRegistrationRateStatistics --verbosity quiet` | `5` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | build passes |
| Real workbook normalization | `/tmp/ipweb-stat-department-registration-rate-final/normalized/*.normalized.xlsx` | `dataRowCount=8023`, `dataChecksum=42e6c085184323452a85dd57d5050ab1a61bde61b979b62ca2c1679b574ca55e` |
| Real workbook JSON replay | `/tmp/ipweb-stat-department-registration-rate-final/stat-department-registration-rate-outcome.json` | `8023 -> 7991`, `issues=0` using local scratch lookup DB |
| Local MSSQL replay | `/tmp/ipweb-stat-department-registration-rate-mssql/stat-department-registration-rate-mssql-outcome.json` + `/tmp/ipweb-stat-department-registration-rate-mssql/mssql-summary.txt` | `7991` committed rows, `RPT_SEQ=0..7990`, `SEQ_RPT=7991` |
| Bootstrap DB render | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/render-result.json` | `database=IPWEB_STAT_DEPT_REG_RATE_IT`, `selected_row_count=147`, `universityKeyPrefix=UNI-` |
| Shared-bootstrap JSON replay | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-json-outcome.json` + `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-write-plan.json` | `8023 -> 8005`, `issues=0`, no DB side effects |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-mssql-outcome.json` + `/tmp/ipweb-stat-dept-reg-rate-bootstrap/mssql-summary.txt` | `8005` committed rows, `RPT_SEQ=0..8004`, `SEQ_RPT=8005` |
| Shared-bootstrap write-plan / DB parity | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-write-plan.json` vs `/tmp/ipweb-stat-dept-reg-rate-bootstrap/db-rows.tsv` | ordered parity passed across all persisted business columns |

## Key boundary conditions

1. `Published == 2` rows must skip before numeric parsing.
2. raw title/unit rows must match the real merged-cell materialization width `11`.
3. `REGISTER_PERCENT` must keep legacy 2-decimal rounding even though the target DDL allows 4 decimals.
4. `FEATURES` must keep named entities like `&reg;` unchanged while still escaping `'`.
5. local scratch lookup miss for non-active schools must skip the row, not surface a validation issue; shared bootstrap school-list seed may legitimately remove that miss if the source-of-truth school list still contains the university.
6. `註冊率調整規則` is documentation-only input; importer must not silently recompute the percent field from companion-sheet formulas.
