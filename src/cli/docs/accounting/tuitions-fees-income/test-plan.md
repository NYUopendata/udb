# ACCOUNTING_TUITIONS_FEES_INCOME Test Plan

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-29
- Changelog:
  - 1.3.0 / 2026-04-29: Added direct Seed-stage convergence guard removing tuition-fees-income adapter stage wrappers.
  - 1.2.0 / 2026-04-28: Added Seed adapter-mode boundary, stage trace, and fail-stop scenarios for W1 `財2-2`.
  - 1.1.0 / 2026-04-23: Marked test plan implemented after red-first, green, and real workbook MSSQL acceptance.
  - 1.0.0 / 2026-04-23: Established GWT and AAA cases for W1 `財2-2` migration.

## GWT Scenarios

- Given a `財2-2` source workbook that matches the approved tuition-fees-income report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財2-2` workbook, when the user requests a non-writing import, then the system produces reviewable tuition-fees-income rows without database side effects.
- Given legacy `財2-2` headers, when the report is imported, then the same business fields are recognized as in the legacy ImportExcel flow.
- Given a report missing required tuition-fees-income columns, when the report is imported, then it is rejected before writeable rows are produced.
- Given a report containing an invalid year, amount, or percent, when the report is imported, then it is rejected before writeable rows are produced.
- Given school master data contains a matching school id, when a report is imported, then the stored school key follows the legacy lookup result.
- Given accepted rows are committed to the report table, when keys are assigned, then each report row receives the legacy report key shape.
- Given a source workbook has been committed to the report table, when final acceptance runs, then every compared table value and every numeric column total matches the source-derived business data.
- Given `tuitions-fees-income import` is migrated to direct Seed-stage mode, when the importer is inspected, then it does not accept the local legacy `TrackedPipelineExecutor`.
- Given a successful direct Seed-stage import, when the public CLI outcome is projected, then `StageTrace` remains `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Given the normalized workbook is missing `總收入`, when direct Seed-stage import runs, then it halts after `ReadSource`, returns `MissingRequiredHeader`, and does not enter write stages.
- Given `tuitions-fees-income import` has completed direct Seed-stage convergence, when architecture tests inspect the CLI assembly, then no `TuitionsFeesIncomeSeed*Stage` adapter wrapper classes remain.

## AAA Test Cases

- Arrange a workbook using the current official `財2-2` normalized header vocabulary; Act import without writing; Assert accepted row count, year type, source type, school key, tuition income, total income, and percent.
- Arrange a workbook using legacy `財2-2` headers; Act import; Assert each legacy header maps to the equivalent tuition-fees-income business field.
- Arrange a workbook missing `總收入`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook with accounting parentheses in numeric columns; Act import; Assert the amount value is negative.
- Arrange normalized percent header `學雜費收入占總收入比率%`; Act import `25`; Assert stored percent is `25`.
- Arrange normalized percent header `學雜費收入占總收入比率%`; Act import `0.25`; Assert stored percent is `0.25`.
- Arrange an invalid percent token; Act import; Assert `InvalidPercent`.
- Arrange school master data with a matching school id; Act resolve report rows; Assert the padded school code receives the stored school key.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for the same `財2-2` report; Act final acceptance; Assert row count, row values, numeric totals, and sequence position match.
- Arrange current `TuitionsFeesIncomeImporter`; Act constructor reflection; Assert no public constructor accepts `TrackedPipelineExecutor`.
- Arrange a valid normalized workbook; Act direct Seed-stage import; Assert public stage trace order remains legacy-compatible.
- Arrange a workbook missing `總收入`; Act direct Seed-stage import; Assert `ReadSource`-only stage trace, `MissingRequiredHeader`, no persistence result, and no `PrepareWrite` trace.
- Arrange the direct Seed tuition-fees-income slice; Act inspect accounting stage types; Assert `TuitionsFeesIncomeSeedReadSourceStage`, `TuitionsFeesIncomeSeedValidateStage`, `TuitionsFeesIncomeSeedApplyBusinessRulesStage`, `TuitionsFeesIncomeSeedShapeTargetStage`, `TuitionsFeesIncomeSeedPrepareWriteStage`, `TuitionsFeesIncomeSeedCommitStage`, and `TuitionsFeesIncomeSeedProjectResultStage` are absent.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_TUITIONS_FEES_INCOME` table columns in order.
- DataTable column names must equal the target table columns in order.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
- `AccountingSeedSupportBoundaryTests` must prove `TuitionsFeesIncomeImporter -> TuitionsFeesIncomeSeedPipeline` and no `TuitionsFeesIncomeSeed*Stage` adapter wrappers remain.
