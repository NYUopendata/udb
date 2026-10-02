# Registration3 最終 staged review

請獨立 review staged code／contract／QA／實際驗收。先 findings，無則明列 PASS 與限制。已讀 legacy三FrmStat*RegistrationRateStatistics，diff限定3family。原Seed七階段、合法1:1 Shape／Rows reference不變；private parser、readonly Period DTO/query、數值容量與numeric-only HTML conversion、System nullable、原SEQ transaction allocated key−1重複匯入修正。

證據：packet registration/，workdir /tmp/student-registration-role-20261002；compiled133 red53 controls80；focused155/fullCLI1324/Python146/build0；fresh3compile0errors/26student182/accounting11/77。相同source全JSON／22/20/17allfields／schema／兩輪16010/1440/292、SEQ17742；nineactualnegative七hash不變及fullperiod還原。Formal references NOT_RUN，Linuxlegacy受COE限制。

重核 verify-acceptance.py allsource/wholeplans/before+after；live只讀capture7hash對after；校150/period3、完整periodexactrestore、CHECK0。key−1先wide減再checked，合法key2147483648，NOW_VALUE>MAX各table，globalkeys令各table有gap正常。SQL保QuerySingleOrDefault無TOP1/ACTIVE/ORDER，duplicateinactive仍fail。8對抗oracles先PASS，嚴格sourcepins不可自rehash放寬。已批准與before差異請核contract-qa／amendment；文字沒有NFKC。

Hook: git diff --cached --check及既有safe SQL/secret hook；完整legacy hook沿Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md，沒有當作已跑。

精確 staged：
```text
plan/reviews/migration-batch-closeout/2026-10-02-registration-role-architecture-review.md
plan/reviews/migration-batch-closeout/2026-10-02-registration-role-design-review.md
plan/reviews/migration-batch-closeout/2026-10-02-registration-role-oracle-review.md
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/contracts/narratives/student-stat-department-registration-rate-statistics.md
src/cli/docs/contracts/narratives/student-stat-system-registration-rate-statistics.md
src/cli/docs/contracts/narratives/student-stat-university-registration-rate-statistics.md
src/cli/docs/contracts/student-stat-department-registration-rate-statistics.contract.yaml
src/cli/docs/contracts/student-stat-system-registration-rate-statistics.contract.yaml
src/cli/docs/contracts/student-stat-university-registration-rate-statistics.contract.yaml
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/README.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/acceptance-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/after-architecture-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/before-architecture-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/before-reimport-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/capture-db.py
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/compiled-red.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/contract-qa.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/html-decoder-probe.txt
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/review-process.md
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/schema-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/source-manifests.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/validation-facts.json
src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/registration/verify-acceptance.py
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatDepartmentRegistrationRateStatisticsPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatSystemRegistrationRateStatisticsPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatUniversityRegistrationRateStatisticsPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatSystemRegistrationRateStatisticsDataModel.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StatSystemRegistrationRateStatisticsDataTable.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatDepartmentRegistrationRateStatisticsPeriodQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatSystemRegistrationRateStatisticsPeriodQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatUniversityRegistrationRateStatisticsPeriodQueryService.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDepartmentRegistrationRateStatisticsPeriodKeyResolvers.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDepartmentRegistrationRateStatisticsPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatDepartmentRegistrationRateStatisticsValueParser.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSystemRegistrationRateStatisticsPeriodKeyResolvers.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSystemRegistrationRateStatisticsPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatSystemRegistrationRateStatisticsValueParser.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatUniversityRegistrationRateStatisticsPeriodKeyResolvers.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatUniversityRegistrationRateStatisticsPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Student/StatUniversityRegistrationRateStatisticsValueParser.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatDepartmentRegistrationRateStatisticsPeriodQueryTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatDepartmentRegistrationRateStatisticsRoleTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatSystemRegistrationRateStatisticsPeriodQueryTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatSystemRegistrationRateStatisticsRoleTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatUniversityRegistrationRateStatisticsPeriodQueryTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/StatUniversityRegistrationRateStatisticsRoleTests.cs
src/cli/tests/python/test_registration_role_acceptance_oracle.py
```
