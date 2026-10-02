# StudentInternshipInstitution Test Design

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-26

## GWT scenarios

| Scenario | Given | When | Then |
| --- | --- | --- | --- |
| Grouped-header normalization | A raw `學21` sheet with title + grouped headers + subgroup headers | Python normalization runs | It emits a flat-header workbook with `學系代碼` / `學制名稱` / `投保*` / `待遇*` columns. |
| Flat-header import | A normalized `學21` workbook row | Business rules run | It creates 1 institution row and 8 equity rows. |
| Raw compatibility path | A test workbook keeps the original grouped header block | Reader loads the worksheet | It still normalizes headers without mutating data rows. |
| Dual-source inference | File names contain `高教` or `技職` | Data source is inferred | Rows are tagged `HEDB` or `TVEDB`. |
| Sequential MSSQL import | HEDB rows are already committed | TVEDB import runs next | `rpt_seq` offsets from existing table max and does not collide on PK. |

## AAA tests

| Test | Arrange | Act | Assert |
| --- | --- | --- | --- |
| `test_gwt_student_internship_institution_sheet_is_flattened_from_grouped_headers` | grouped-header workbook | normalize | flat headers, provenance prefix, row count |
| `Import_flat_headers_creates_institution_and_equity_write_plan` | flat workbook + fake resolvers | import | parent/detail write plan, deterministic id, 9 prepared rows |
| `Import_raw_header_block_flattens_to_legacy_command_shape` | grouped-header workbook fixture | import | raw compatibility path stays green |
| `Data_source_inference_supports_tech_vocational_paths` | `高教` / `技職` paths | infer | returns `HEDB` / `TVEDB` |
| `Deterministic_identifier_is_stable_and_within_ddl_limit` | same source-intrinsic fields twice | create id | same id, length <= 70 |
| `Sql_persistence_offsets_rpt_seq_from_existing_rows` | recording context with pre-existing max `rpt_seq` | commit | new rows continue after existing max |
| `test_gwt_student_internship_contract_supplies_slice_specific_system_det_rows` | slice contract | render bootstrap smoke | `SYS_SYSTEM_DET` overrides are present |

## Technical guards

- JSON provider has no database side effects.
- `--dry-run --target mssql` remains a structured failure.
- Acceptance DB must be rendered from repo ERD DDL and slice contract, not hand-written SQL.
- Bootstrap create-database SQL must preserve zh-TW `varchar` lookup seeds through Traditional Chinese collation.
