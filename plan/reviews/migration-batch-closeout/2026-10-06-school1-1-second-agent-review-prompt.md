# 校1-1 第二 agent 覆核範圍

實作者：school_normalization；覆核者：root。

本批補共用 Python 的 mapping 追溯資訊、校1-1 固定正規化入口，以及原始 Excel 直接對 JSON／SQL 的逐列驗收。既有業務規則與寫入語意保持，舊格式相容入口依使用者要求拒絕。

請檢查來源與 manifest 綁定、表頭／列數拒絕、獨立原件預期值、業務與格式責任、回歸測試、隔離 SQL 双輪及回滾證據。不得以 normalized 產物產生 expected，不得將正式 metadata 未驗升格。

檔案清單（封存與本 review 文件另隨批次納入）：

```text
plan/reviews/migration-batch-closeout/2026-10-06-school1-1-normalization-red-review.json
plan/reviews/migration-batch-closeout/2026-10-06-school1-1-normalization-second-agent-review-prompt.md
plan/reviews/migration-batch-closeout/2026-10-06-school1-1-original-data-review.json
plan/reviews/migration-batch-closeout/2026-10-06-school1-1-schema-remediation-review.json
src/cli/docs/contracts/narratives/school-fees-charges-standards.md
src/cli/docs/contracts/schemas/school-normalized-sheet-manifest.schema.json
src/cli/docs/contracts/school-fees-charges-standards.contract.yaml
src/cli/docs/school/report-migration/handoff.md
src/cli/docs/school/report-migration/python-layer-inventory-2026-10-06.md
src/cli/docs/school/report-migration/school-migration-checklist.md
src/cli/docs/school/report-migration/school-migration-checklist.yaml
src/cli/docs/school/report-migration/school1-1-normalization/README.md
src/cli/docs/school/report-migration/school1-1-normalization/acceptance-summary.json
src/cli/docs/school/report-migration/school1-1-normalization/architecture-review.json
src/cli/docs/school/report-migration/school1-1-normalization/evidence-archive.json
src/cli/docs/school/report-migration/school1-1-normalization/evidence/school1-1-normalization-evidence.tar.gz
src/cli/docs/school/report-migration/school1-1-normalization/reproduce/root_original_review.py
src/cli/docs/school/report-migration/school1-1-normalization/reproduce/run_acceptance.py
src/cli/docs/school/report-migration/school1-1-normalization/reproduce/verify_architecture.py
src/cli/docs/school/report-migration/worklog.md
src/cli/docs/shared-workbook-normalization/migration-sop.md
src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SchoolFeesImporterTests.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SchoolFeesNormalizedBoundaryTests.cs
src/cli/tests/python/test_school11_generic_provenance.py
src/cli/tests/python/test_school_fees_acceptance.py
src/cli/tools/acceptance/verify_school_fees_mssql_acceptance.py
src/cli/tools/excel/workbook_normalization/_artifacts.py
src/cli/tools/excel/workbook_normalization/orchestrator.py
```
