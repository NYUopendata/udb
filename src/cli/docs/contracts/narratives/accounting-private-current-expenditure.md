# Contract Narrative: ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../accounting-private-current-expenditure.contract.yaml`
- Changelog:
  - 2.0.0 / 2026-10-02: Source-grain role, approved ToEven and transaction/schema correction before red-first.
  - 1.2.0 / 2026-04-29: Replaced private-current-expenditure Seed adapter wrappers with direct Seed stage interfaces.
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-7`.
  - 1.0.0 / 2026-04-24: Established the W3 `財2-7` CLI import narrative.

## Version 2.0.0

本張經來源程式核對發現百分比midpoint差異，使用者2026-10-02明示同意恢復legacy ToEven。此修正先補正負midpoint red；正式oracle既有ToEven保留，不改oracle掩蓋runtime差異。

Rules每個來源列產生一個readonly business record，含來源識別及十組具名amount／percent decimal，不是raw DTO或target row清單。先讀完整必要欄位，再正規化學校代碼、既有QueryService解析key、解析year，最後按PERSONNEL、AGENCY、DEPRECIATION、SCHOLARSHIP、SUBSIDIZE、MAINTENANCE、INTEREST_EXPENSE、INVESTMENT_LOSS、OTHER、TOTAL順序交錯解析amount／percent。每列首個AccountingImportException保留全部Issues，跨列保留順序；其他exception fail-stop，有錯不得進Shape／Commit。

Shape單獨擁有十類目標列映射與固定順序，完整materialize後交Prepare；不得查詢、解析或rounding。TOTAL在legacy insert明確持久化，必須保留來源TOTAL而非重算。Trace由N→10N／10N→10N改為N→N／N→10N，此為2.0明示變更；JSON write plan shape不變，midpoint數值依核准修正。SQL配號修正另依persistence2.0。

金額沿既有CLI保留decimal，不做文件舊稱的四位rounding；百分比恢復舊WinForms兩位ToEven，正负1.225→正负1.22，正负1.235→正负1.24。除了此明示核准差異，保留既有parser與錯誤次序。一般真實來源parity不能代替正負midpoint案例。

## Version 1.2.0

`private-current-expenditure import` is the seventh direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `PrivateCurrentExpenditureSeedPipeline` binds `PrivateCurrentExpenditureReadSourceStage`, `PrivateCurrentExpenditureValidateStage`, `PrivateCurrentExpenditureApplyBusinessRulesStage`, `PrivateCurrentExpenditureShapeTargetStage`, `PrivateCurrentExpenditurePrepareWriteStage`, `PrivateCurrentExpenditureCommitStage`, and `PrivateCurrentExpenditureProjectResultStage` without `PrivateCurrentExpenditureSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W3 `財2-7` source interpretation, target table, one-source-row to ten-expenditure-row expansion, amount and percent parsing, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.1.0

This amendment moves `private-current-expenditure import` orchestration to `Infrastructure.Seed.DataPipeline` in adapter mode. The existing private-current-expenditure stages remain the behavior source for header validation, one-source-row to ten-expenditure-row expansion, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Version 1.0.0

This contract covers W3 `財2-7`, the private-school current-expenditure report. The CLI migration must preserve `FrmAccountingPrivateCurrentExpenditure.cs` behavior, especially one-source-row to ten-expenditure-row expansion and file-name based `YEAR_TYPE`.

## Context Bindings

- `finance_statement_2_7` binds to source sheet `財2-7`.
- `accounting-private-current-expenditure` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingPrivateCurrentExpenditure.cs` is the legacy behavior source.
- `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and ten expenditure amount/percent pairs. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `PrivateCurrentExpenditureSeed*Stage` adapter wrappers, successful stage trace order, and missing required header halt before write stages.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.private_current_expenditure.persistence`.

## Rule Bindings

Each source school row expands into `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, and `TOTAL` rows. `YEAR_TYPE` follows the legacy file-name rule: private-school files resolve to `SY`, unmatched names resolve to `N/A`. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, amount/percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums.
