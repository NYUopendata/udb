# 校1-1 review 範圍

使用 migration-batch-closeout 的第二agent審查流程。校1-1新增CLI、原件hash綁定、JSON／SQL七階段與獨立驗收器；NBSP轉空白，相容字CLI保留、SQL承接既有CP950轉換。

檢查legacy等價、交易rollback、stage職責、測試與證據缺口；依嚴重度列finding。對照legacy ImportExcel/OpenData/School/FrmSirdSchoolFeesChargesStandards.cs。正式DB連線禁止。完整結果見同目錄second-agent-review。

已驗build、.NET 1589 passed／1 skipped、Python322 passed、2JSON／雙輪SQL／兩profile各rollback/retry。歷史RED缺口保留；formal schema/reference不在離線範圍。

本批檔案：

- `Docs/COE/2026-10-03-school11-behavior-red-evidence-gap.md`
- `Docs/COE/README.md`
- `plan/reviews/migration-batch-closeout/2026-10-05-school11-second-agent-review.md`
- `src/cli/config/school-normalization.headers.json`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/accounting-preprocessor.contract.yaml`
- `src/cli/docs/contracts/narratives/accounting-preprocessor.md`
- `src/cli/docs/contracts/narratives/school-fees-charges-standards.md`
- `src/cli/docs/contracts/schemas/school-normalization-batch-result.schema.json`
- `src/cli/docs/contracts/schemas/school-normalization-config.schema.json`
- `src/cli/docs/contracts/schemas/school-normalization-validation-report.schema.json`
- `src/cli/docs/contracts/schemas/school-normalized-sheet-manifest.schema.json`
- `src/cli/docs/contracts/school-fees-charges-standards.contract.yaml`
- `src/cli/docs/school/report-migration/handoff-2026-10-03.md`
- `src/cli/docs/school/report-migration/handoff.md`
- `src/cli/docs/school/report-migration/inventory-2026-10-03.json`
- `src/cli/docs/school/report-migration/inventory-2026-10-03.md`
- `src/cli/docs/school/report-migration/school-fees-charges-standards-proposal.md`
- `src/cli/docs/school/report-migration/school-fees-charges-standards-proposal.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- `src/cli/docs/school/report-migration/school11-acceptance-2026-10-05.json`
- `src/cli/docs/school/report-migration/school11-acceptance-2026-10-05.md`
- `src/cli/docs/school/report-migration/school11-acceptance-plan.md`
- `src/cli/docs/school/report-migration/school11-green-2026-10-03.json`
- `src/cli/docs/school/report-migration/school11-normalization-evidence-2026-10-03.json`
- `src/cli/docs/school/report-migration/school11-review-2026-10-03.md`
- `src/cli/docs/school/report-migration/school11-source-observations-2026-10-03.json`
- `src/cli/docs/school/report-migration/school11-source-preservation-decision-2026-10-05.md`
- `src/cli/docs/school/report-migration/school11-target-encoding-amendment-proposal.md`
- `src/cli/docs/school/report-migration/school11-target-encoding-amendment-proposal.yaml`
- `src/cli/docs/school/report-migration/worklog-2026-10-03.md`
- `src/cli/docs/school/report-migration/worklog.md`
- `src/cli/docs/shared-workbook-normalization/migration-sop.changelog.md`
- `src/cli/docs/shared-workbook-normalization/migration-sop.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SchoolFeesCommand.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SchoolFeesDataModel.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SchoolFeesPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Program.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/SchoolFeesSystemQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesImporter.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesPipelineStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/School/SchoolFeesContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SchoolFeesImporterTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/SchoolFeesChargesStandardsTests.cs`
- `src/cli/tests/python/test_normalize_excel_entrypoint.py`
- `src/cli/tests/python/test_school_fees_acceptance.py`
- `src/cli/tests/python/test_tools_layout.py`
- `src/cli/tools/acceptance/verify_school_fees_mssql_acceptance.py`
- `src/cli/tools/excel/workbook_normalization/orchestrator.py`
