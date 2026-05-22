# STAT_STUDENT_STATISTICS Test Design

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-22

## GWT scenarios

| Scenario | Given | When | Then |
| --- | --- | --- | --- |
| Raw STAT header block | A worksheet with title/unit rows and row-3 STAT headers | The reader loads the worksheet | It selects row 3 as headers and does not modify the data row cells. |
| Gender expansion | A valid source row with `男=58`, `女=158`, `計=216` | Business rules run | Two rows are produced in Male/Female order with `STATUS=Normal`, `GRADE=0`, `DATA_SOURCE=STAT`. |
| Source invariant failure | A row where `計 != 男 + 女` | Business rules run | Import fails with `TotalMismatch` before prepare/write. |
| SQL persistence | A write plan with one row | MSSQL persistence commits | `STAT_STUDENT_KEY` is allocated from `SEQ_RPT`, `TRX_DATE` is set at commit, and one DataTable is bulk inserted. |

## AAA tests

| Test | Arrange | Act | Assert |
| --- | --- | --- | --- |
| `Header_map_accepts_stat_p3_raw_aliases_with_unicode_separator` | Real raw header labels | Build map | Maps `日間∕進修別`, `學校代號`, `科系代號`, `系所名稱`. |
| `Read_detects_stat_p3_student_count_header_block_without_mutating_data_rows` | Test workbook with title/unit/header/data rows | Reader read | Source shape is `stat_p3_student_count_header_block`; row cells stay unchanged. |
| `Apply_business_rules_defaults_stat_slice_values_and_expands_gender_rows` | Valid raw row and fake resolvers | Validate + apply | Two rows and fixed legacy defaults. |
| `Apply_business_rules_rejects_rows_when_total_does_not_match_gender_sum` | Invalid total | Apply | `TotalMismatch`. |
| `Stat_student_statistics_data_table_uses_target_table_column_shape` | Persistence model row | Create DataTable | Column order and required/optional shape match ERD DDL. |
| `Sql_persistence_allocates_stat_student_keys_bulk_inserts_and_commits` | Write plan, recording context, fake sequence | Commit | Allocated key, transaction commit, correct table name. |

## Technical guards

- DTO/domain/write-plan/persistence model remain separate types.
- JSON provider has no database side effects.
- `--dry-run --target mssql` remains a structured failure.
- MSSQL acceptance must be run from bootstrap-rendered DDL/seed artifacts, not hand-written SQL.
