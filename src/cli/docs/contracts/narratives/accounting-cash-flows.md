# Contract Narrative: ACCOUNTING_CASH_FLOWS_STATEMENT

Document metadata:
- Version: 5.0.0
- Status: implemented
- Last updated: 2026-10-06
- Changelog:
  - 2026-10-06: 校正現行學校查詢說明，對齊已核准的 shared.university_lookup 3.0.0；不變更 runtime。
  - 5.0.0 / 2026-10-02: Remove the lookup selector under runtime2.0; shared-university-lookup2.1 remains authoritative.
  - 3.4.0 / 2026-04-29: Replaced cash-flow Seed adapter wrappers with direct Seed stage interfaces.
  - 3.3.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W1 `財2-1`.
  - 3.2.0 / 2026-04-23: Added a dry-run/database-write conflict guard and aligned write-plan dry-run state with selected persistence target.
  - 3.1.0 / 2026-04-23: Corrected legacy equivalence for SysSequence key generation, university lookup, QueryService SQL, YEAR_TYPE fallback, and DATA_SOURCE fallback.
  - 3.0.0 / 2026-04-23: Added provider-selected persistence target, JSON artifact output, and MSSQL commit contract bindings.
  - 2.0.0 / 2026-04-23: Added semantic bindings for the structured YAML contract and moved human-readable contract meaning out of YAML.
  - 1.1.0 / 2026-04-23: Added optional read-only university lookup and preprocessing clarifications.
  - 1.0.0 / 2026-04-23: Established the initial narrative for the cash-flow dry-run import contract.

## Version 5.0.0

學校查詢只有一個 QueryService 行為，依 [shared.university_lookup 3.0.0](../shared-university-lookup.contract.yaml) 保留既有四字元匹配、ACTIVE=Y、IS_OLD 為 NULL 或非 Y、DISTINCT key/name 與唯一候選拒絕。CURRENT／state 屬呈現端事項；Closed、Reorganized 或無 state 的合格來源仍回傳來源 master key，各表缺校策略不變。`--university-lookup` 不再接受，拒絕語意由 runtime2.0 定義。3.0 取代歷史 2.1 的 CURRENT 資格；歷史版本的 passthrough 與雙策略敘述不適用目前版本。

## Version 3.4.0
`cash-flows import` is the first direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `CashFlowsSeedPipeline` binds `ReadSourceStage`, `ValidateStage`, `ApplyBusinessRulesStage`, `ShapeTargetStage`, `PrepareWriteStage`, `CommitStage`, and `ProjectResultStage` without `CashFlowsSeed*Stage` adapter wrappers.

The public CLI outcome remains unchanged: successful imports still project the seven public `StageTrace` entries, and validation failures still halt before write stages. The direct conversion is runtime-only; it does not change header mapping, cash-flow row transformation, persistence table, JSON/MSSQL behavior, or source-to-database acceptance rules.

## Version 3.3.0
This amendment moves `cash-flows import` orchestration to `Infrastructure.Seed.DataPipeline` in adapter mode. The existing cash-flow stages remain the behavior source for header validation, one-row cash-flow mapping, amount parsing, write-plan shape, persistence behavior, dry-run target semantics, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport` for context, trace recording, and error mapping.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `CashFlowsSeed*Stage` adapter wrappers, successful stage trace order, and missing business cash-flow header halt after `ReadSource`.

## Version 3.2.0
`--dry-run` is a non-writing request. If a user combines it with `--target mssql`, the import must stop with `DryRunTargetConflict` before reading source data or creating a persistence adapter. A write plan's dry-run flag must reflect the selected persistence target instead of being hard-coded.

## Version 3.1.0
The import flow now treats legacy equivalence as the acceptance source for persisted values. Dry-run can still read the database and must use the legacy university-key lookup semantics. `YEAR_TYPE` and `DATA_SOURCE` are file-name based and fall back to `N/A` when legacy tokens are absent. Dapper is allowed as the query tool, but it must preserve the legacy SQL predicate.

## Version 3.0.0
The import flow now commits through a persistence provider. The default provider remains JSON, but JSON output is an artifact path rather than the full write plan on stdout. MSSQL is an explicit provider and is the only path with database side effects.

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
- `persistence_summary` means stdout reports the result of the selected persistence provider, not the full write plan payload.
- `provider_selected` means commit behavior is selected by `--target` and implemented by a persistence adapter.

## Preprocessing Bindings
- `accounting.excel_normalization.preprocessor` is the upstream contract that converts source workbooks into normalized acceptance workbooks.
- `source_hash_unchanged` verifies that preprocessing does not mutate the source workbook.
- `data_rows_checksum_preserved` verifies that normalized data rows preserve source data cell values after the preprocessor rules run.
- `configured_header_row_count` requires a single output header row for downstream import.
- `metadata_sections_excluded` removes definition, note, and source sections from normalized data.
- `column_count_mismatch_blocks_artifacts` means a failed mapping must not leave partial workbook, manifest, or validation artifacts.

## Persistence Bindings
- `accounting.report_persistence.port` is the provider abstraction used by the Commit stage.
- `accounting.cash_flows_statement.persistence` is the report-specific adapter contract for `ACCOUNTING_CASH_FLOWS_STATEMENT`.
- `--target json` is the default and requires `--output`; it writes a JSON artifact and has no database side effects.
- `--target mssql` uses `ConnectionStrings:Opendata`, legacy SysSequence key allocation, transaction, and bulk insert.
- `--dry-run` is retained as an alias for the JSON target.
- `DryRunTargetConflict` prevents a non-writing request from being combined with an explicit database-writing target.

## Rule Bindings
- `file_name` is the only source for resolving `YEAR_TYPE`; unmatched file names produce `N/A`.
- `data_source.resolver = file_name` maps file naming to the import data source; unmatched file names produce `N/A`.
- `university_key.strategy = single_query_service` uses shared.university_lookup 3.0.0 source-master eligibility without a CURRENT/state requirement; no alternate CLI selector exists.
- `compatibility_trace_mode = Legacy` is an artifact label, not an alternate strategy.
- `UniversityLookupUnavailable` is emitted when the required query connection is unavailable.
- A missing university record maps to an empty key, matching legacy `Public.GetUniversityKey`.
- `thousands_separator`, `decimal_point`, `leading_sign`, and `parentheses_negative` are the accepted amount-token classes.

## Quality Bindings
- `po_review`, `system_architecture_review`, and `qa_planner_review` are review gate states.
- `implementation_review_rounds = 3` records the minimum implementation review depth already completed before this contract revision.
