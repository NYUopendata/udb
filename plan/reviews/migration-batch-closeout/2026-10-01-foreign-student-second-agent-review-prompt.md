# 本批獨立 review prompt

Version: 1.0.0；2026-10-01；scope: 既有七階段角色修復、查詢邊界與資料驗收。

請先列嚴重度與來源行號，核對nullable counts、15/8/10列順序、grade/percent、查詢SQL/params/error mapping、單次plan/Commit、額外public APIs是否必要，以及驗收事實是否混同預期／歷史。補審QA case單一目標與business／technicalguard區分。

舊檔 ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs；新檔Student/StatForeignStudentStatisticsPipelineStages.cs、Queries/StatForeignStudentStatisticsReportMasterQueryService.cs與tools/verify_stat_foreign_student_statistics_mssql_acceptance.py。

驗證：CLI561／Python39／build／Roslyn、真實source／JSON／隔離MSSQL488766筆、113 buckets與25欄schema；不操作production DB。刻意偏差：無新業務偏差；1→10係既有0.3.0修補。

精確 staged scope（此review prompt本身另加於commit）：

```text
Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md
Docs/COE/README.md
plan/reviews/migration-batch-closeout/2026-10-01-foreign-student-closeout.md
plan/reviews/migration-batch-closeout/2026-10-01-foreign-student-second-agent-review-prompt.md
plan/reviews/migration-batch-closeout/2026-10-01-foreign-student-second-agent-review.md
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/contracts/narratives/student-stat-foreign-student-statistics.md
src/cli/docs/contracts/student-stat-foreign-student-statistics.contract.yaml
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/README.md
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/architecture-diagrams.md
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/cash-flows-control.mmd
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/comparison.html
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/comparison.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/conformance-checks.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/empty-source-probe.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/expected-design.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/expected.mmd
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/foreign-actual.mmd
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/importer-comparison.csv
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/main-method-graph.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/student-method-graph.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/verification.json
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/post-fix/README.md
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/Program.cs
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/SchemaProbe.csproj
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/verify-conformance.py
src/cli/docs/student/report-migration/handoff.md
src/cli/docs/student/report-migration/stat-foreign-student-statistics/README.md
src/cli/docs/student/report-migration/stat-foreign-student-statistics/acceptance-evidence.md
src/cli/docs/student/report-migration/stat-foreign-student-statistics/acceptance-facts-2026-10-01.json
src/cli/docs/student/report-migration/stat-foreign-student-statistics/architecture-review-facts.json
src/cli/docs/student/report-migration/stat-foreign-student-statistics/architecture-review.md
src/cli/docs/student/report-migration/stat-foreign-student-statistics/bootstrap-summary-2026-10-01.json
src/cli/docs/student/report-migration/stat-foreign-student-statistics/public-helper-bypass-probe.json
src/cli/docs/student/report-migration/stat-foreign-student-statistics/test-design.md
src/cli/docs/student/report-migration/student-migration-checklist.md
src/cli/docs/student/report-migration/worklog.md
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatForeignStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatForeignStudentStatisticsReportMasterQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsRptMstKeyResolvers.cs
src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/StudentSeedBoundaryTests.cs
src/cli/tests/IPWeb.AccountingImport.IntegrationTests/StatForeignStudentStatisticsImporterIntegrationTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatForeignStudentStatisticsReportMasterResolverTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatForeignStudentStatisticsTests.cs
src/cli/tools/verify_stat_foreign_student_statistics_mssql_acceptance.py
```

以上為最終實作commit 392ab8e8b7debefb44f0cf9ba3912a56593f196f 的精確範圍；其後SOP docs commit僅收尾共同規範與commit refs。
