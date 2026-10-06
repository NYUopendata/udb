# 校14 HTTP與報表第二agent review

請核對ApplyBusinessRules→checker及ProjectResult→exporter邊界、原值保留、失敗語意、CreateNew與HTTP不阻斷SQL。Root已逐關覆核A–E，包含39行為RED、5TRX、Roslyn與獨立全欄SQL／Excel／HTTP oracle。

本批scope（最終stage以git cached清單核對）：

- `plan/reviews/migration-batch-closeout/2026-10-06-school14-http-report-mapping-template.md`
- `src/cli/docs/contracts/school-sird-opendata-website-list.contract.yaml`
- `src/cli/docs/school/report-migration/handoff.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/README.md`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/expected-graph.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-acceptance-2026-10-06.md`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-acceptance-receipt.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-contract-2026-10-06.md`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-evidence/manifest.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-evidence/school14-http-report-evidence.tar.gz`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-root-review.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/observed-graph.json`
- `src/cli/docs/school/report-migration/worklog-2026-10-06-school14-http-report.md`
- `src/cli/docs/school/report-migration/worklog.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdOpenDataWebsiteListCommand.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListExcelReportExporter.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListHttpUrlChecker.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListImporter.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/School/SirdOpenDataWebsiteListContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/SirdOpenDataWebsiteListImporterTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdOpenDataWebsiteListHttpReportTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdOpenDataWebsiteListTests.cs`
- `src/cli/tools/acceptance/school14_http_report_probe.py`
- `src/cli/tools/acceptance/school_sird_opendata_website_list_acceptance.py`

驗證：.NET2960／1既有skip、Python524、39新tests重跑、Roslyn39／7／420／0；真SQL1324列、8報告1764details、真localhost8checks與晚報表race。檢查git diff --cached --check與repository pre-commit hook後才能commit。

核可差異與剩餘限制見mapping及目前acceptance。正式schema／reference與147校外網未跑。
