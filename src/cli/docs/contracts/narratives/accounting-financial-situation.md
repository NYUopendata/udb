# Contract Narrative: ACCOUNTING_FINANCIAL_SITUATION

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../accounting-financial-situation.contract.yaml`
- Changelog:
  - 1.3.0 / 2026-04-29: Replaced financial-situation Seed adapter wrappers with direct Seed stage interfaces.
  - 1.2.0 / 2026-04-27: Adopted `Infrastructure.Seed.DataPipeline` through adapter mode for the shared `financial-situation import` pipeline while preserving the existing CLI outcome shape.
  - 1.1.0 / 2026-04-27: Added the W4 `財2-9/114年全部畫面` private CPA audit source profile under the same `financial-situation import` command and `ACCOUNTING_FINANCIAL_SITUATION` target.
  - 1.0.0 / 2026-04-24: Established and implemented the shared W2 `財1-6-113` plus `財1-6-114` CLI import narrative.

## Version 2.0.0

Rules 保持每來源一筆 typed business record，完成既有解析、readonly 學校查詢及私校件數核對。六個具名 nullable integer 區分未提供與明示零；私校 NONE 永遠有值，其他類別依既有 positive-total 與標籤規則決定，零或負 total 不觸發明細解析。來源重複列及順序保留，錯誤仍依來源列累積，每列第一個例外停止該列。

Shape 依既定七類順序建立目標列並立即 materialize，不查詢、不解析。公立 TRACE存在由追蹤結果文字決定，FACTOR為null、RESULT優先結果欄再fallback追蹤文字；私校TRACE的FACTOR是tracking detail。Prepare與persistence的輸入值不變。

公共trace的Rules output及Shape input改為來源筆數，Shape output與PreparedRowCount維持展開筆數。這是major相容性變更，不保留以展開筆數冒充來源粒度的舊trace。

2026-10-02使用者採認保留現行行為：ACTIVE=N、年度與學校整組upsert，參見persistence2.0。以下舊version描述僅為歷史；2.0與Rule Bindings為現行基準。本批不變更SQL adapter、query predicate或mixed-write materialization；schema enforcement差距及MT01另行追蹤。

## Version 1.3.0

`financial-situation import` is the sixth direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `FinancialSituationSeedPipeline` binds `FinancialSituationReadSourceStage`, `FinancialSituationValidateStage`, `FinancialSituationApplyBusinessRulesStage`, `FinancialSituationShapeTargetStage`, `FinancialSituationPrepareWriteStage`, `FinancialSituationCommitStage`, and `FinancialSituationProjectResultStage` without `FinancialSituationSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W2 `財1-6` public source interpretation, W4 `財2-9/114年全部畫面` private CPA audit source interpretation, target table, row expansion, count mismatch validation, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.2.0

The `financial-situation import` pipeline is now the first accounting importer to run through the shared `Infrastructure.Seed.DataPipeline` execution model. This is an adapter-mode adoption: the existing report stages remain the behavior source for this pilot, and Seed owns orchestration, fail-stop execution, and internal step status.

The CLI response remains backward compatible. Public `StageTrace` still reports the same stage names and counts that downstream command tests already consume. When a stage fails, the Seed execution records the later stages as not run internally; the CLI outcome projects only the legacy-compatible successful-stage trace list and returns the mapped validation issues.

The adapter scope is intentionally limited to this import contract until all accounting importers have equivalent tests and Seed definitions. The removal gate for the old local executor and old pipeline tests is defined in `src/cli/docs/shared-cli-runtime/infrastructure-seed-adoption-plan.md`.

## Version 1.1.0

The contract now covers two source profiles for the same target table. Public `財1-6` sheets keep the original one-row-to-many-situations expansion. Private `財2-9/114年全部畫面` uses a dedicated source profile because each school appears as paired physical source rows after normalization and the tracking explanation belongs to the first logical school row.

This is not a new table and not a new command. Both source profiles write `ACCOUNTING_FINANCIAL_SITUATION` through `financial-situation import`; only header recognition and row expansion differ before the shared write plan.

`尚需追蹤名單1` remains outside this source profile until its business semantics are confirmed. It is normalized as a separate sheet, but it is not merged into persistence behavior by this amendment.

## Version 1.0.0

This contract covers the public-school financial-situation report family in W2. The CLI migration must preserve `FrmAccountingFinancialSituation.cs` behavior, especially variable row expansion and the `TRACE` row shape.

## Context Bindings

- `finance_statement_1_6_113` binds to source sheet `財1-6-113年度查核(已更新至115年3月)`.
- `finance_statement_1_6_114` binds to source sheet `財1-6-114年度查核(已更新至115年3月)`.
- `private_cpa_audit_114` binds to W4 source sheet `114年全部畫面`.
- `accounting-public-financial-situation-113` and `accounting-public-financial-situation-114` bind to the normalization config mappings.
- `accounting-private-cpa-audit-114` binds to the private CPA audit normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingFinancialSituation.cs` is the legacy behavior source.
- `ACCOUNTING_FINANCIAL_SITUATION` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, audit range, six count columns, one trace-explanation column, and comment. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

For W4 `114年全部畫面`, normalization produces one flattened header row with `檢查年度`, school identity, audit range, no-abnormality marker, tracking detail, tracking total count, result explanation, and comment. The preprocessor is allowed to materialize merged cells and merge paired result-explanation rows because those are presentation repairs for a human-maintained workbook. It must not preserve unlabeled placeholder columns.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `FinancialSituationSeed*Stage` adapter wrappers, successful public stage trace order, private CPA audit count-mismatch halt, and missing required header halt.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.financial_situation.persistence`.

## Rule Bindings

Each source school row expands only for non-empty situation cells. Expansion order follows the normalized header order and remains `NONE`, `IMPROVE`, `REVISE`, `RECOVER`, `INQUIRY`, `OTHER`, then `TRACE`. Public `TRACE` uses null `FACTOR` and `COUNT = 0`; `RESULT` uses the explicit result when present, otherwise trace text. Both profiles use `ACTIVE = N` under version 2.0.

For the private CPA audit profile, every logical school row emits a `NONE` row so the private reporting view has a left-side base row. `未發現重大異常情形 = V` maps to `COUNT = 1`; otherwise it maps to `COUNT = 0`. Tracking details are parsed into the same `IMPROVE`, `REVISE`, `RECOVER`, `INQUIRY`, and `OTHER` situation codes. If the source total is positive and the parsed label sum is zero (including explicit zero-valued labels), the total is recorded as `IMPROVE` for import continuity and later review. If the parsed label sum is nonzero and conflicts with the positive source total, the importer must fail with `PrivateCpaAuditCountMismatch`.

When tracking detail text is present, the profile also emits a `TRACE` row with the original detail text in `FACTOR` and `COUNT = 0`. Result explanation and comment are copied to each expanded row.

## Quality Bindings

The first implementation pass must include variable-row expansion tests, optional result/comment propagation tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`.

Nonpositive private totals skip detail parsing. Existing numeric overflow remains an unexpected import error; this role refactor does not add new range validation or rewrite error categories.
