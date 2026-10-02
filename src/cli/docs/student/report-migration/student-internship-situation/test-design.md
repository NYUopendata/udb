# StudentInternshipSituation Test Design

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-26

## GWT scenarios

| Scenario | Given | When | Then |
| --- | --- | --- | --- |
| Grouped-header normalization | A raw `學20` sheet with title + grouped headers + subgroup headers + gender row | Python normalization runs | It emits a flat-header workbook with canonical `暑假實習*` and `全學年實習人次*` columns. |
| Flat-header import | A normalized `學20` workbook row | Business rules run | It creates 1 situation row, 10 stats rows, and 5 hours rows. |
| Raw compatibility path | A test workbook keeps the original 4-row header block | Reader loads the worksheet | It still normalizes headers without mutating data rows. |
| Summer alias guard | File uses `暑期實習` in raw header rows | Header mapping runs | Summer stats/hours are still written into `summer` detail rows. |
| Year female merged-header guard | `全學年實習` raw `人數` label only appears on the first merged cell | Reader loads the worksheet | The year female count is still materialized into the `year/Female` detail row. |
| Sequential MSSQL import | HEDB rows are already committed | TVEDB import runs next | All three target tables offset from existing max `rpt_seq` and do not collide on PK. |

## AAA tests

| Test | Arrange | Act | Assert |
| --- | --- | --- | --- |
| `test_gwt_student_internship_situation_sheet_is_flattened_from_grouped_headers` | 4-row grouped-header workbook | normalize | flat headers, provenance prefix, row count |
| `Import_flat_headers_creates_situation_stats_and_hours_write_plan` | flat workbook + fake resolvers | import | parent/detail write plan, deterministic id, 16 prepared rows |
| `Import_raw_header_block_flattens_to_legacy_command_shape` | grouped-header workbook fixture | import | raw compatibility path stays green, `summer` and `year/Female` rows are present |
| `Deterministic_identifier_is_stable_and_within_ddl_limit` | same source-intrinsic fields twice | create id | same id, length <= 50 |
| `Deterministic_identifier_throws_when_exceeding_ddl_limit` | long identifiers | create id | fail-fast with `IdentifierTooLong` |
| `Sql_persistence_offsets_rpt_seq_from_existing_rows` | recording context with pre-existing max `rpt_seq` | commit | new rows continue after existing max on all three tables |

## Technical guards

- JSON provider has no database side effects.
- `--dry-run --target mssql` remains a structured failure.
- Acceptance DB must be rendered from repo ERD DDL and slice contract, not hand-written SQL.
- `SYS_SYSTEM_DET` seeds remain local acceptance-only reference rows; deterministic ids must not depend on their persisted codes.
