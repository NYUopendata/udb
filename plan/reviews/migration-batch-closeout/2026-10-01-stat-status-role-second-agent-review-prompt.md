# STAT 休／退學 final closeout review

依 migration-batch-closeout skill／shared SOP 1.19.0，請先列 findings（嚴重度／路徑／行號），核行為回歸、legacy 不等價、stage 邊界與缺漏證據；無 findings 需明示與剩餘限制。此範圍未要求全學生 PASS。

## 批次

- 兩 pipeline 忠實沿用既有泛型 Seed；Apply one accepted sourcegrain，Shape 原 17/13 targets＋ordinal university aggregation，Prepare audit／placeholder。
- report-only parser 移 stage private；period 以既有 readonly QueryService/DTO pattern，原 SQL runtime literal、單筆 cardinality 與錯誤不變。
- 同 transaction SEQ_RPT keys checked RPT_SEQ；both DataTables materialized before first Bulk、兩 Bulk／一次 Commit；nullable model/table 與四表 canonical DDL 對齊。
- signed Int32 source literal 不變；subtotal 與 summary 用 long，超 Int32 summary 在 Shape fail-stop。
- readonly schema-probe optional factory-method，default Create control PASS；無 runtime engine、mock branch、新來源filter。

Legacy：ImportExcel/OpenData/Student/FrmStatSuspendStudentStatistics.cs、FrmStatUniversitySuspendStudentStatistics.cs、FrmStatDropOutStudentStatistics.cs、FrmStatUniversityDropOutStudentStatistics.cs。Canonical DDL 在 Docs/ERD/HEIP_114_PRODUCTION/tables/相同四表.md。未改 legacy 專案。

## 精確 staged scope（加入本 prompt／final review 前）

- plan/reviews/migration-batch-closeout/2026-10-01-stat-status-role-architecture-review.md
- plan/reviews/migration-batch-closeout/2026-10-01-stat-status-role-design-review.md
- plan/reviews/migration-batch-closeout/2026-10-01-stat-status-role-oracle-review.md
- src/cli/docs/contracts/CHANGELOG.md
- src/cli/docs/contracts/narratives/student-stat-drop-out-student-statistics.md
- src/cli/docs/contracts/narratives/student-stat-suspend-student-statistics.md
- src/cli/docs/contracts/student-stat-drop-out-student-statistics.contract.yaml
- src/cli/docs/contracts/student-stat-suspend-student-statistics.contract.yaml
- src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/Program.cs
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/README.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/acceptance-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/actual-db-schema.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/architecture-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/before-architecture.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/capture-db.py
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/contract-qa.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/datatable-model-schema.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/review-process.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/verify-acceptance.py
- src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatDropOutStudentStatisticsCommand.cs
- src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatSuspendStudentStatisticsCommand.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatDropOutStudentStatisticsPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatSuspendStudentStatisticsPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatDropOutStudentStatisticsDataModels.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatDropOutStudentStatisticsDataTables.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatSuspendStudentStatisticsDataModels.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatSuspendStudentStatisticsDataTables.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatDropOutStudentStatisticsPeriodQueryService.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatSuspendStudentStatisticsPeriodQueryService.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDropOutStudentStatisticsPeriodKeyResolvers.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDropOutStudentStatisticsPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDropOutStudentStatisticsValueParser.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSuspendStudentStatisticsPeriodKeyResolvers.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSuspendStudentStatisticsPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSuspendStudentStatisticsValueParser.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/StatDropOutStudentStatisticsContracts.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/StatSuspendStudentStatisticsContracts.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/StatDropOutStudentStatisticsImporterFunctionalTests.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/StatSuspendStudentStatisticsImporterFunctionalTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatDropOutStudentStatisticsRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatDropOutStudentStatisticsTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatSuspendStudentStatisticsRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatSuspendStudentStatisticsTests.cs
- src/cli/tests/python/test_stat_status_acceptance_oracle.py

## 驗證

- Contract0.2.0／QA與design review PASS；formal compiled red55：32 assertions fail／23 controls pass，填後expanded Unit75＋Functional12 PASS。
- Fresh before／after Roslyn /tmp/student-stat-status-role-20261001/{before,after}-execution.json；after26/182、三compilation semantic0；wrapper14→12。獨立 architecturegate PASS 才 fullCLI844：562unit＋46integration＋190functional＋37architecture＋9analyzer。Python目前90 PASS、build0errors。
- /tmp/student-stat-status-role-20261001/{suspend,dropout}/acceptance-facts.json：真實source18986/38989 ×28 raw lexical exact、150source-derived references covering148／missing0、before/after ordered wholewriteplan exact（metadata亦exact）、independent all-fields detail/summary source oracle。
- 兩輪MSSQL：suspend645524 detail＋50660summary／SEQ696184；dropout1013714＋78078／SEQ1091792。四表22/19與21/18 actualDDL全欄包含varchar/nvarchar exact type／null／byte lengths，model＋DataTable全對齊；所有2run rowvalues/key/rptseq exact（TRX_DATE只驗format，clock具單元固定值）。
- actual secondBulk CHECK failure，firstBulk＋bothSEQallocations rollback；duplicateperiod18986／19447Unavailable、noPrepare/noCommit。post-negative兩表完整export與SEQmetadata hash exact before snapshots，/tmp各profile negative-facts.json與ledger/outcomes有實際證據。
- Oracle兩項P2已修（exactcolumnset、canonicalSQLtype），六regressions與metadata核PASS。當前最終oracle已完整兩profile PASS，之後只清空行尾與token→cell_value無語意變更；Python90再PASS。請用最終stage版本獨立重跑oracle兩profile及六tests。
- git diff --cached --check PASS；bash /tmp/student-effect-safe-hook.sh 原hook SQL／secret兩checks PASS。rootLinux legacy/net48 hook不適用沿Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md，不重跑Windows targets，不更改sharedhook、不聲稱remoteCI；commit程序只暫時停用該不適用hook。

刻意差異：sourcegrain／targetstage與trace歸位；修正重跑PK、subtotalwrap及summaryoutofrange與nullableinfra。JSON plan不變；原legacy同token、zeros、ordering；不改unknown-school skip／periodpredicate。SYS_B_UNIVERSITY與period用授權fixture，正式reference NOT_RUN；舊provenance與本次rawSHA不同保留兩者。其餘22 pipeline待完整role/helper重審，另既有CITY／HEIP建置SQL／助學HEDBsource deferred不升格。

Repository packet：src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/。請只review、不要修改runtime或重建兩隔離DB。finalreview落同目錄2026-10-01-stat-status-role-second-agent-review.md。
