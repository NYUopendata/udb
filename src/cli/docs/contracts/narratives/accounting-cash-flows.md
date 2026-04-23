# Contract Narrative: ACCOUNTING_CASH_FLOWS_STATEMENT

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 2.0.0 / 2026-04-23: Added semantic bindings for the structured YAML contract and moved human-readable contract meaning out of YAML.
  - 1.1.0 / 2026-04-23: Added optional read-only university lookup and preprocessing clarifications.
  - 1.0.0 / 2026-04-23: Established the initial narrative for the cash-flow dry-run import contract.

## Version 2.0.0
`accounting-cash-flows.contract.yaml` is now a machine contract. It stores identifiers, operators, references, artifact types, command tokens, and allowed values only. Human-readable rationale and interpretation live in this narrative.

## Version 1.1.0
The import flow gained an optional `--university-lookup dapper` mode. The default remains passthrough, so existing dry-run acceptance behavior is preserved unless the option is explicitly selected.

## Version 1.0.0
The initial scope was a deterministic dry-run write plan for `ACCOUNTING_CASH_FLOWS_STATEMENT`, based on normalized `財2-1` input, without formal database writes.

## Context Bindings
- `finance_statement_2_1` binds to the source sheet labelled `財2-1`.
- `ImportExcel/OpenData/Financial/FrmAccountingCashFlowsStatement.cs` is the legacy behavior source used for rule parity.
- `ACCOUNTING_CASH_FLOWS_STATEMENT` is the target table represented by the dry-run write plan.
- `dry_run_write_plan` means the CLI projects rows that would be written but does not persist them.
- `dry_run_only` excludes sequence allocation and formal database side effects from this contract version.

## Preprocessing Bindings
- `accounting.excel_normalization.preprocessor` is the upstream contract that converts source workbooks into normalized acceptance workbooks.
- `source_hash_unchanged` verifies that preprocessing does not mutate the source workbook.
- `data_rows_checksum_preserved` verifies that normalized data rows preserve source data cell values after the preprocessor rules run.
- `configured_header_row_count` requires a single output header row for downstream import.
- `metadata_sections_excluded` removes definition, note, and source sections from normalized data.
- `column_count_mismatch_blocks_artifacts` means a failed mapping must not leave partial workbook, manifest, or validation artifacts.

## Rule Bindings
- `establishment_type`, `file_name`, and `header_wording` are the ordered sources for resolving `YEAR_TYPE`.
- `data_source.resolver = file_name` maps file naming to the import data source, with `ACCOUNTING` as the default.
- `university_key.default_mode = passthrough` keeps prototype behavior independent from database lookup.
- `university_key.optional_mode = dapper` enables read-only lookup through the CLI query adapter.
- `UniversityLookupUnavailable` is emitted when Dapper lookup is requested but its required connection source is not available.
- `UniversityLookupNotFound` is emitted when no current non-old university record maps the input university id.
- `thousands_separator`, `decimal_point`, `leading_sign`, and `parentheses_negative` are the accepted amount-token classes.

## Quality Bindings
- `po_review`, `system_architecture_review`, and `qa_planner_review` are review gate states.
- `implementation_review_rounds = 3` records the minimum implementation review depth already completed before this contract revision.
