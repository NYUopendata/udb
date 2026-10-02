# Test Design: STAT_DROP_OUT_STUDENT_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-03

## Unit Tests (`StatDropOutStudentStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_drop_out_statistics_grouped_header_aliases` | raw `學14` grouped-header aliases and `科系代號(113版)` map to the expected field set |
| `Normalize_university_id_preserves_alphanumeric_school_codes` | `UniversityCode.FromText` parity keeps `1R04` while still zero-padding numeric ids |
| `Apply_business_rules_expands_detail_rows_and_uses_legacy_dropout_status_tokens` | each accepted source row expands to `13` detail rows, preserves `學期`, and keeps legacy dropout-status tokens |
| `Apply_business_rules_rejects_student_initiated_subtotal_mismatch` | `學生自請退學小計` must equal the 7 student-initiated reason counts |
| `Prepare_write_projects_detail_and_university_summary_rows` | write plan contains both detail and derived university summary rows |
| `Data_model_member_names_match_detail_and_university_columns` | data model constructor members stay aligned with both target DDLs |
| `Data_tables_use_target_table_shapes` | bulk `DataTable` schemas match the detail and summary target tables |
| `Json_persistence_writes_dual_table_artifact_without_database_side_effects` | JSON target emits dual-table artifact only |
| `Sql_persistence_commits_detail_and_university_tables` | MSSQL target allocates `SEQ_RPT` keys, bulk inserts both tables, and commits |

## Integration Tests (`StatDropOutStudentStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_raw_grouped_header_block_without_mutating_data_rows` | raw workbook title/unit/grouped-header block can be read directly |
| `Read_accepts_python_normalized_flat_headers` | normalized workbook can be ingested as the SOP primary path |

## Functional Tests (`StatDropOutStudentStatisticsCommandTests.cs`, `StatDropOutStudentStatisticsImporterFunctionalTests.cs`)

| Test | Behavior |
| --- | --- |
| `Invalid_university_lookup_mode_returns_structured_failure` | invalid `--university-lookup` returns structured failure |
| `Dry_run_rejects_mssql_target_to_prevent_database_side_effects` | `--dry-run` plus `--target mssql` is rejected |
| `Json_target_without_output_returns_structured_failure` | JSON target requires `--output` |
| `Import_raw_grouped_header_block_expands_detail_and_university_rows` | raw rows expand to detail plus summary rows and keep grouped-header semantics intact |
| `Import_missing_required_reason_header_halts_before_prepare_write` | grouped-header omissions fail before persistence |

## Python normalization tests (`test_normalize_student_excel.py`)

| Test | Behavior |
| --- | --- |
| `test_gwt_stat_drop_out_student_sheet_is_flattened_from_raw_grouped_header_block` | exact real-workbook title/unit/grouped-header block flattens to the canonical normalized shape |

## Acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Python normalization test | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_drop_out_student_sheet_is_flattened_from_raw_grouped_header_block"` | `學14` normalization test passes |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter StatDropOutStudentStatistics -v minimal` | `16` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | build passes |
| Real workbook normalization | `/tmp/ipweb-stat-drop-out-student-real/artifacts/*.normalized.xlsx` | `dataRowCount=38989`, `dataChecksum=0a2b4a6b8894b190fb5ef54fff86b92b838e34660853d83efe0959592be791a9` |
| Real workbook JSON replay | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/dropout-json-outcome.json` | `38989 -> 545896`, `issues=0`, no DB side effects |
| Bootstrap DB render | `/tmp/ipweb-stat-drop-out-student-bootstrap/bootstrap-summary.json` | `database=IPWEB_STAT_DROP_OUT_STUDENT_IT`, `selected_row_count=150`, `universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/dropout-mssql-outcome.json` + `/tmp/ipweb-stat-drop-out-student-bootstrap/run/acceptance-facts.json` | detail `506857`, summary `39039`, `SEQ_RPT=545896` |
| Shared-bootstrap write-plan / DB parity | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/detail-write-plan.psv` / `university-write-plan.psv` vs DB exports | ordered parity passed across all persisted business columns in both tables |

## Key boundary conditions

1. `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` 不能有獨立 importer；學校層 summary 只能從 detail rows derive。
2. raw `學期間退學人數總計` / `學生自請退學小計` / `學校勒令退學小計` 只能驗證 12 個原因欄位總和，不能寫進 target table。
3. `學14` data-year 會同時落在 `113/1` 與 `113/2`，不能像 `學13` 一樣固定單一 semester。
4. factor mapping 必須固定為 `L001..L012`，且 `DROPOUT_STATUS` 保留 legacy token。
5. alphanumeric `UNIVERSITY_ID`（例如 `1R04`）必須沿用 `UniversityCode.FromText` 保留原樣。
6. `DEPARTMENT_NAME` 需要 NFKC 正規化，否則 JSON artifact 與 SQL `varchar` persisted value 會失去 ordered parity。
