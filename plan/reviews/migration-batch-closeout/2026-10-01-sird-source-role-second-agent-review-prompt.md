# SIRD3 second-agent final review

請以code review檢查staged全批、行為回歸、七階段角色、legacy差異與驗收完整性。只review，不修改runtime或DB。

Rules sourcegrain／Shape4 Participation與Cooperation；College保留合法identity與兩性同列。public parsers改stage private；readonly QueryDTO且同connection code-first／blankkeyfallback。原MAXoffset只checked，SEQ／transaction不改。College限定三name欄NFKC，raw/source lexical不改；nullable props對齊原DDL。

Baseline HEAD284f24218；legacy Form與command handlers路徑見三contracts。contract／QA design及fresh Roslyn architecture review PASS，oracle三P2修正後PASS。48compiled red=25 assertionfails23controls，fixture/command incidents透明見review-process。

完整CLI963=677unit46integration194functional37architecture9analyzer；Python109含13adversarial；CLIbuild0warning0error（incremental，clean test有既有warnings）。真實六profile來源pins、全writeplan/fullDB19／14／19/schema比對；兩輪6872／17648／18202，SEQ6872／17648／0。每庫actualBulk CHECK constraint失敗後target／metadata／schema全hash不变，missing school fail-stop，scope還原。workdir /tmp/student-sird-source-role-20261001，本批acceptance-facts與schema-facts可交叉核對。正式reference NOT_RUN，授權source-derived／contract fixtures，不宣稱正式驗收。

刻意差異：CooptruncatedInt32上界拒絕InvalidCount；SQL offset溢位fail-beforeBulk；College三namesNFKC：department4/chinese33/english7 cells。beforeDBloss2/33/7=42与NFKC變化不同事实。無engine/accounting/reader/DDL變更。

驗證：git diff --cached --check；staged SQL／secret hook subset（/tmp/student-effect-safe-hook.sh）；legacy root .NET48 Linux例外見既有COE。未含temp／Excel／localconfig／credentials。

請先列severity+fileline findings，核對negative/facts/stage無逃逸。無finding則明示PASS及formal reference剩餘風險。結果寫2026-10-01-sird-source-role-final-review.md。

精確staged檔案：
```
plan/reviews/migration-batch-closeout/2026-10-01-sird-source-role-architecture-review.md
plan/reviews/migration-batch-closeout/2026-10-01-sird-source-role-design-review.md
plan/reviews/migration-batch-closeout/2026-10-01-sird-source-role-oracle-review.md
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/contracts/narratives/student-sird-college-grand-people-statistics-and-degree-info.md
src/cli/docs/contracts/narratives/student-sird-international-university-cooperation.md
src/cli/docs/contracts/narratives/student-sird-participation-statistics.md
src/cli/docs/contracts/student-sird-college-grand-people-statistics-and-degree-info.contract.yaml
src/cli/docs/contracts/student-sird-international-university-cooperation.contract.yaml
src/cli/docs/contracts/student-sird-participation-statistics.contract.yaml
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/README.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/acceptance-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/after-architecture-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/before-architecture-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/before-text-loss-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/capture-db.py
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/compiled-red.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/contract-qa.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/review-process.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/schema-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/source-manifests.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/validation-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/verify-acceptance.py
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SirdParticipationStatisticsDataModel.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlSirdInternationalUniversityCooperationPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlSirdParticipationStatisticsPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/SirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/SirdParticipationReferenceQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdCollegeGrandPeopleStatisticsAndDegreeInfoPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdCollegeGrandPeopleStatisticsAndDegreeInfoResolvers.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdInternationalUniversityCooperationPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdInternationalUniversityCooperationValueParser.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdParticipationStatisticsPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdParticipationStatisticsResolvers.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdParticipationStatisticsValueParser.cs
src/cli/src/IPWeb.AccountingImport.Contracts/Student/SirdInternationalUniversityCooperationContracts.cs
src/cli/src/IPWeb.AccountingImport.Contracts/Student/SirdParticipationStatisticsContracts.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdInternationalUniversityCooperationImporterFunctionalTests.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdParticipationStatisticsImporterFunctionalTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdCollegeGrandPeopleStatisticsAndDegreeInfoRoleTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdCollegeGrandPeopleStatisticsAndDegreeInfoTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdInternationalUniversityCooperationRoleTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdInternationalUniversityCooperationTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdParticipationStatisticsRoleTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdParticipationStatisticsTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdSourceReferenceQueryTests.cs
src/cli/tests/python/test_sird_source_acceptance_oracle.py
```
