# ACCOUNTING_CASH_FLOWS_STATEMENT Test Plan

Document metadata:
- Version: 1.6.0
- Status: implemented
- Last updated: 2026-04-29
- Changelog:
  - 1.6.0 / 2026-04-29: Added direct Seed-stage convergence guard removing cash-flow adapter stage wrappers.
  - 1.5.0 / 2026-04-28: Added Seed adapter-mode boundary, stage trace, and fail-stop scenarios for W1 `財2-1`.
  - 1.4.0 / 2026-04-23: Rewrote GWT and AAA entries into business-behavior semantics and moved implementation checks into technical guards.
  - 1.3.0 / 2026-04-23: Added MSSQL acceptance verifier scenario for source XLSX row values and numeric sums.
  - 1.2.0 / 2026-04-23: Updated lookup, sequence, YEAR_TYPE, and DATA_SOURCE cases to legacy equivalence behavior.
  - 1.1.0 / 2026-04-23: Added config-driven preprocessor scenarios, Dapper lookup scenarios, shared domain value-object checks, and DTO resolver coverage.
  - 1.0.0 / 2026-04-23: Established the initial cash-flow import test plan.

## GWT Scenarios
- Given a 財2-1 source workbook that matches the approved financial-report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given a 財2-1 data row that does not match the approved report column shape, when the source is normalized, then that report is rejected and no accepted report artifact is produced.
- Given an accepted 財2-1 workbook, when the user requests a non-writing import, then the system produces reviewable cash-flow rows without database side effects.
- Given legacy 財2-1 headers, when the report is imported, then the same business fields are recognized as in the legacy ImportExcel flow.
- Given a report missing required cash-flow columns, when the report is imported, then the report is rejected before any writeable cash-flow rows are produced.
- Given a report containing an invalid year or amount, when the report is imported, then the report is rejected before any writeable cash-flow rows are produced.
- Given school master data cannot be read, when a report is imported, then no school key is silently guessed and no writeable cash-flow rows are produced.
- Given school master data contains a matching school id, when a report is imported, then the stored school key follows the legacy lookup result.
- Given accepted rows are committed to the report table, when keys are assigned, then each report row receives the legacy report key shape.
- Given a source workbook has been committed to the report table, when final acceptance runs, then every compared table value and every numeric column total matches the source-derived business data.
- Given a user explicitly asks for a dry run, when the same command also asks for database write, then the system rejects the request instead of writing data.
- Given database persistence fails before commit, when the report import ends, then no successful commit is recorded.
- Given `cash-flows import` is migrated to direct Seed-stage mode, when the importer is inspected, then it does not accept the local legacy `TrackedPipelineExecutor`.
- Given a successful direct Seed-stage import, when the public CLI outcome is projected, then `StageTrace` remains `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Given the normalized workbook is missing a required business cash-flow header, when direct Seed-stage import runs, then it halts after `ReadSource`, returns `MissingRequiredHeader`, and does not enter write stages.
- Given `cash-flows import` has completed direct Seed-stage convergence, when architecture tests inspect the CLI assembly, then no `CashFlowsSeed*Stage` adapter wrapper classes remain.

## AAA Test Cases
- Arrange a workbook using the current official 財2-1 header vocabulary; Act import without writing; Assert the accepted row count, year type, source type, school key, and cash-flow amounts match business expectations.
- Arrange a source workbook and its approved normalization rules; Act normalize; Assert the source remains unchanged, the accepted data checksum is preserved, and only one business header row remains.
- Arrange a source workbook with a data row that is shorter than the approved report shape; Act normalize; Assert the report is rejected and no accepted artifact is produced.
- Arrange a workbook using legacy 財2-1 headers; Act import; Assert each legacy header still maps to the equivalent cash-flow business field.
- Arrange a workbook missing the final cash-flow total column; Act import; Assert the report is rejected as missing required business data.
- Arrange a workbook amount expressed with legacy accounting parentheses; Act import; Assert the value is treated as a negative cash-flow amount.
- Arrange report source names, year-type names, and school ids used by legacy imports; Act normalize those values; Assert they match the legacy business codes.
- Arrange school master data with one matching school and one missing school; Act resolve report rows; Assert the matching row receives the stored school key and the missing row does not invent one.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for the same 財2-1 report; Act final acceptance; Assert row count, row values, numeric totals, and sequence position match.
- Arrange a non-writing request that also asks for database write; Act validate command options; Assert the request is rejected before source data is read.
- Arrange a database persistence failure before commit; Act commit; Assert the database commit boundary is not marked successful.
- Arrange a mutable contract shape; Act contract governance checks; Assert mutable contract data is rejected.
- Arrange a direct bypass of the approved pipeline boundary; Act contract governance checks; Assert boundary bypass is rejected.
- Arrange current `CashFlowsImporter`; Act constructor reflection; Assert no public constructor accepts `TrackedPipelineExecutor`.
- Arrange a valid normalized workbook; Act direct Seed-stage import; Assert public stage trace order remains legacy-compatible.
- Arrange a workbook missing the business cash-flow header; Act direct Seed-stage import; Assert `ReadSource`-only stage trace, `MissingRequiredHeader`, no persistence result, and no `PrepareWrite` trace.
- Arrange the direct Seed cash-flow slice; Act inspect accounting stage types; Assert `CashFlowsSeedReadSourceStage`, `CashFlowsSeedValidateStage`, `CashFlowsSeedApplyBusinessRulesStage`, `CashFlowsSeedShapeTargetStage`, `CashFlowsSeedPrepareWriteStage`, `CashFlowsSeedCommitStage`, and `CashFlowsSeedProjectResultStage` are absent.

## Technical Guards
- `MissingRequiredHeader`, `InvalidAmount`, `InvalidYear`, `UniversityLookupUnavailable`, `DryRunTargetConflict`, and related issue codes are stable machine-readable failure identifiers.
- `IPAC002` and `IPAC013` are analyzer-level governance diagnostics, not business behavior names.
- `DataTable`, Dapper SQL shape, and stage names are implementation guards; they must trace back to a GWT or AAA business behavior above.
- `AccountingSeedSupportBoundaryTests` must prove `CashFlowsImporter -> CashFlowsSeedPipeline` and no `CashFlowsSeed*Stage` adapter wrappers remain.

## QA Review Notes
- Known Contract Guardian：header drift 與 mutable contract 是主要風險，已納入 analyzer/unit tests。
- Unknown Risk Explorer：source workbook 的多列合併標題會讓 CLI 判斷複雜，已移到 Python 前處理並以 checksum 驗證。
- Review Integrator：v1 不做 DB 寫入，避免 sequence、lookup 與 SQL injection 風險進入 prototype 驗收。
