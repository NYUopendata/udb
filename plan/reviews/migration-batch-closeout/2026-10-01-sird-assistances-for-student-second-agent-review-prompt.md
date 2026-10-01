# Second-agent closeout review：學生助學金

請用code review角度，先列severity findings、引用檔案行號；核對legacy equivalence、schema、role邊界、source provenance與缺少驗證，不只看測試green。只讀，不改檔。

批次：SIRD_ASSISTANCES_FOR_STUDENT，新找到技專第三次原始flat303列113/1；七階段Seed direct API、QueryService/read-only DTO、單plan/port、JSON與MSSQL。來源clarification、schema-probe option擴充及既有Python stale-import修正納入本批。

對照legacy：ImportExcel/OpenData/School/FrmSirdAssistancesForStudent.cs、ImportExcel/OpenDataInputModel/School/SIRD_ASSISTANCES_FOR_STUDENT.cs、Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_ASSISTANCES_FOR_STUDENT.md。新Student/SirdAssistancesForStudent*／Contracts／CommandLine／Persistence。

驗證：26core red再filled；Roslyn0compilation-errors、33/33Seed paths、new7bindings與stage grain守則PASS；final full CLI594/594、Python64/64、build及staged whitespacePASS。真實source303/JSON606/MSSQL606，two runs1212、10groups COUNT/兩money sums與16columnfull ordered parity、sequencecontinuous、schemaexact；facts在packet與/tmp/ipweb-assistance-sop-20261001。二輪redlog/tmp/assistance-sop-replayed-red.log、fullgreen/tmp/assistance-final-green.log。

刻意偏差：來源码由CLI显式HEDB/TVEDB而不再靠正規化後檔名；mixed period拒絕而不是firstrow默蓋；productionDDL主鍵RPT_SEQ由既有SEQ_RPT推導；配置一次全批keys保留legacymale-major順序。未知「校內住宿優惠」不修成D。numeric保留逐欄int.Parse failure→0與負值，C不persist。HEDB真實source尚無，不宣稱驗收。

治理過程修正如review-process.md及reverse-and-gates.md（初次CHANGELOG/guard/green順序未齊，撤回核心fill後按SOP重跑），不可隱瞞。Linux net48 hook範圍限制沿用Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md，本批無legacy變更且完整.NET10必須green。後續board/worklog/handoff與finalreview結論將在commit前同步。

精確staged範圍：

```text
Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md
plan/reviews/migration-batch-closeout/2026-10-01-sird-assistances-for-student-second-agent-review-prompt.md
plan/reviews/migration-batch-closeout/2026-10-01-sird-assistances-for-student-second-agent-review.md
src/cli/config/student-normalization.headers.json
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/contracts/narratives/student-sird-assistances-for-student.md
src/cli/docs/contracts/student-sird-assistances-for-student.contract.yaml
src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/Program.cs
src/cli/docs/student/report-migration/handoff.md
src/cli/docs/student/report-migration/migration-sequence-2026-10-01.md
src/cli/docs/student/report-migration/source-revalidation-2026-10-01.json
src/cli/docs/student/report-migration/student-migration-checklist.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/acceptance-evidence.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/acceptance-facts.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/architecture-facts-2026-10-01.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/architecture.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/bootstrap-summary.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/datatable-model-schema.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/normalization-manifest.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/normalization-validation-report.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/reverse-and-gates.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/review-process.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/sequential-ledger.json
src/cli/docs/student/report-migration/student-sird-assistances-for-student/test-design.md
src/cli/docs/student/report-migration/student-sird-assistances-for-student/verify-architecture.py
src/cli/docs/student/report-migration/worklog.md
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdAssistancesForStudentCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonSirdAssistancesForStudentPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SirdAssistancesForStudentDataModel.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SirdAssistancesForStudentDataTable.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlSirdAssistancesForStudentPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Program.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/SirdAssistancesForStudentReportMasterQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentImporter.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentSeedPipeline.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentSeedPipelineSupport.cs
src/cli/src/IPWeb.AccountingImport.Contracts/Student/SirdAssistancesForStudentContracts.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdAssistancesForStudentCommandTests.cs
src/cli/tests/IPWeb.AccountingImport.IntegrationTests/SirdAssistancesForStudentImporterTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentTests.cs
src/cli/tests/python/test_render_accounting_schema_from_erd.py
src/cli/tools/verify_sird_assistances_for_student_mssql_acceptance.py
```
