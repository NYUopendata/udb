# 學16 Retention final closeout review

依migration-batch-closeout技能與shared SOP1.19.0。請獨立review stagedchanges，全檔清單如下；不修改runtime。原HEAD76cc9254d，當前contract0.3.0／approveddesign＆QA／postfillarchitecture PASS。

修正：Rules sourcegrain、Shape5systemprojection、publicnumericparser去除→stageprivate、periodqueryreadonlyDTO exactSQL、SQLadapterexistingSEQkeychecked−1修PKrepeat、countboundsInvalidCount。JSON原finalwholeplanexact；有意DBRPT_SEQ改continuous＆trace改schoolgrain、rangeerror正確issue。17schema未改。

Red /tmp/student-retention-role-approved-red.log unit25 13FAIL12controls，functional6 1FAIL5controls，integration2PASS（另preflight不混正式）。freshgraph /tmp/student-retention-role-raw.json／facts：26/182semantic0errors、remainingwrapper14仍候選非PASS。先架構gatePASS後fullgreen /tmp/student-retention-role-green.log 786(506+46+188+37+9)；Python84／build0。三data/schema/referencefacts位於canonicalretentionpacket。

Actualsource raw現在SHA643440…、normalization147×18OpenXMLtokens exact；before/after同inputSHAf8dcf…、重新normalizeartifact另SHA且tokenssame。Independentverify-acceptance.py使用--workdir /tmp/student-retention-role-20261001與--db IPWEB_RETENTION_ROLES_20261001可唯讀重跑；SQLCMDPASSWORD只由環境注入，禁止輸出憑證。實際149schoolkeys snapshot涵蓋147來源；8allblankschoolrules存在但target0；5桶127/92/5/35/42，full17columns602two-run／SEQ602／RPT_SEQ0..601／keycontinuous；actualCHECKfailedBulkjointrollback與duplicateperiod147unavailableissueszeroWrite。正式referenceNOT_RUN，不簽production碼。

Scope：只本family及canonicaldocs。temp/raw/normalized/credentials不stage、不push。SQL/secret hook與cachedcheck後再review。Linuxnet48例外Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md，不重跑已禁legacy hook第三段，不宣稱rootfullsolution／remoteCI。

請核完整source／legacy順序、SQLliteral／schema、numericpolicycontrols、源/JSON/DBoracle全部fields（DBread-only）、stage/privatehelpernecessity、singletransaction／failedBulk／bounds；判PASS或precisefinding，結果寫同folder2026-10-01-retention-role-second-agent-review.md。

## staged files

- `plan/reviews/migration-batch-closeout/2026-10-01-retention-role-design-review.md`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/narratives/student-stat-student-retention-rate-statistics.md`
- `src/cli/docs/contracts/student-stat-student-retention-rate-statistics.contract.yaml`
- `src/cli/docs/student/report-migration/handoff.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/README.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/audit-board.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/README.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/acceptance-facts.json`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/architecture-facts.json`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/before-architecture.json`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/before-source-facts.json`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/contract-qa.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/datatable-model-schema.json`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/review-process.md`
- `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/retention/verify-acceptance.py`
- `src/cli/docs/student/report-migration/student-migration-checklist.md`
- `src/cli/docs/student/report-migration/worklog.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatStudentRetentionRateStatisticsCommand.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatStudentRetentionRateStatisticsPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatStudentRetentionRateStatisticsPeriodQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Student/StatStudentRetentionRateStatisticsPeriodKeyResolvers.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Student/StatStudentRetentionRateStatisticsPipelineStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Student/StatStudentRetentionRateStatisticsValueParser.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Student/StatStudentRetentionRateStatisticsContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/StatStudentRetentionRateStatisticsImporterFunctionalTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/RetentionStageRoleTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/StatStudentRetentionRateStatisticsTests.cs`
