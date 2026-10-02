# Test Design: STAT_SUSPEND_STUDENT_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-03

## Unit Tests (`StatSuspendStudentStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_suspend_statistics_grouped_header_aliases` | raw `學13` grouped-header aliases and `科系代號(113版)` map to the expected field set |
| `Header_map_rejects_legacy_new_term_shape` | unexpected shape drift is rejected before business-rule expansion |
| `Normalize_university_id_preserves_alphanumeric_school_codes` | `UniversityCode.FromText` parity keeps `1R04` while still zero-padding numeric ids |
| `Apply_business_rules_expands_detail_rows_and_uses_semester_two` | each accepted source row expands to `17` detail rows and fixes `semester=2` |
| `Apply_business_rules_rejects_suspend_total_mismatch` | `SuspendTotal` must equal the 16 reason counts |
| `Prepare_write_projects_detail_and_university_summary_rows` | write plan contains both detail and derived university summary rows |
| `Data_model_member_names_match_detail_and_university_columns` | data model constructor members stay aligned with both target DDLs |
| `Data_tables_use_target_table_shapes` | bulk `DataTable` schemas match the detail and summary target tables |
| `Json_persistence_writes_dual_table_artifact_without_database_side_effects` | JSON target emits dual-table artifact only |
| `Sql_persistence_commits_detail_and_university_tables` | MSSQL target allocates `SEQ_RPT` keys, bulk inserts both tables, and commits |

## Integration Tests (`StatSuspendStudentStatisticsWorksheetReaderIntegrationTests.cs`)

| Test | Behavior |
| --- | --- |
| `Read_detects_raw_grouped_header_block_without_mutating_data_rows` | raw workbook title/unit/grouped-header block can be read directly |
| `Read_accepts_python_normalized_flat_headers` | normalized workbook can be ingested as the SOP primary path |

## Functional Tests (`StatSuspendStudentStatisticsCommandTests.cs`, `StatSuspendStudentStatisticsImporterFunctionalTests.cs`)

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
| `test_gwt_stat_suspend_student_sheet_is_flattened_from_raw_grouped_header_block` | exact real-workbook title/unit/grouped-header block flattens to the canonical normalized shape |

## Acceptance gates

| Gate | Command / evidence | Expected result |
| --- | --- | --- |
| Python normalization test | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_suspend_student_sheet_is_flattened_from_raw_grouped_header_block"` | `學13` normalization test passes |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter StatSuspendStudentStatistics -v minimal` | `17` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | build passes |
| Real workbook normalization | `/tmp/ipweb-stat-suspend-student-real/*.normalized.xlsx` | `dataRowCount=18986`, `dataChecksum=4f140f0c3c84cb9becee773750995d13a249ae4f45cba5f51f1a8f516f2eb70e` |
| Real workbook JSON replay | `/tmp/ipweb-stat-suspend-student-real/json-outcome.json` | `18986 -> 348092`, `issues=0`, no DB side effects |
| Bootstrap DB render | `/tmp/ipweb-stat-suspend-student-bootstrap/bootstrap-summary.json` | `database=IPWEB_STAT_SUSPEND_STUDENT_IT`, `selected_row_count=150`, `universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-suspend-student-real/mssql-outcome.json` + `/tmp/ipweb-stat-suspend-student-bootstrap/db-summary.psv` | detail `322762`, summary `25330`, `SEQ_RPT=348092` |
| Shared-bootstrap write-plan / DB parity | `/tmp/ipweb-stat-suspend-student-real/detail-write-plan.psv` / `university-write-plan.psv` vs DB exports | ordered parity passed across all persisted business columns in both tables |

## Key boundary conditions

1. `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` 不能有獨立 importer；學校層 summary 只能從 detail rows derive。
2. raw `SuspendTotal` 只能驗證 16 個原因欄位總和，不能寫進 target table。
3. `學13` data-year 是 `113/2`，即使 raw workbook 路徑落在 `114年度`。
4. `科系代號(113版)` / `科系代號\n(113版)` 必須 alias 到 canonical `科系代碼`。
5. alphanumeric `UNIVERSITY_ID`（例如 `1R04`）必須沿用 `UniversityCode.FromText` 保留原樣。
6. `DEPARTMENT_NAME` 需要 NFKC 正規化，否則 JSON artifact 與 SQL `varchar` persisted value 會失去 ordered parity。
