# 境外生最終 staged review

Review-only：請 findings severity/paths/lines優先、無 findings明示 PASS與限制。核 source/legacy等價、role/helper必要性、真实端口、rollback与whole資料，不修改runtime/DB、不新建agent。可寫最終review檔；不重跑已PASS fullsuite。

摘要：原Seed七stage無擴，原source三profile原grain、Shape15/8/10與targetcode/round2/caps；私有Rulesgrammar/internal原header兩callerimmutableutility；signed legacy/countbounds/subtotal math修正；原readonlyDTO master SQL僅去新增ORDER；原transaction checked allocator及preBulk materialization。

Legacy：ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs 與ImportExcel/Public.cs GetRptMstKey。当前raw与歷史raw wholeSHA不同，但三完整矩陣lexical EXACT，pins分開；acceptance bundle只是原normalized sheets lexical-identical packaging，用原ReadAll，不新增runtime入口，也不把production三request宣稱同transaction。

精確staged（含本prompt）：
- plan/reviews/migration-batch-closeout/2026-10-02-foreign-role-architecture-review.md
- plan/reviews/migration-batch-closeout/2026-10-02-foreign-role-design-review.md
- plan/reviews/migration-batch-closeout/2026-10-02-foreign-role-second-agent-review-prompt.md
- plan/reviews/migration-batch-closeout/2026-10-02-foreign-role-second-agent-review.md
- src/cli/docs/contracts/CHANGELOG.md
- src/cli/docs/contracts/narratives/student-stat-foreign-student-statistics.md
- src/cli/docs/contracts/student-stat-foreign-student-statistics.contract.yaml
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/README.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/acceptance-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/after-architecture-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/before-architecture-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/bundle-provenance.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/capture-db.py
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/compiled-red.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/contract-qa.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/review-process.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/schema-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/source-manifests.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/source-version-parity.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/validation-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/foreign/verify-acceptance.py
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStatForeignStudentStatisticsPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatForeignStudentStatisticsReportMasterQueryService.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsHeaderMapBuilder.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsValueParser.cs
- src/cli/tests/IPWeb.AccountingImport.IntegrationTests/StatForeignStudentStatisticsImporterIntegrationTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatForeignStudentStatisticsReportMasterQueryRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatForeignStudentStatisticsRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StatForeignStudentStatisticsTests.cs
- src/cli/tests/python/test_foreign_role_acceptance_oracle.py

驗證：compiled64/46Assertred18control後fill，design/architecture/tool獨立PASS；CLI1447/Python162/fullbuild0w0e；essential63warning包括62既有與1newassert warning已修，fullgreen0warning。freshRoslyn3compile0diag／37/259/student26/182/accounting11/77/wrapper4原合法identity，Apply以原methodgroup/Func需manual dispatch核Effect。Unit86／integration16含lateShape2與lateemptyprofile0lookup。repo packet foreign/acceptance-facts.json 為 before/after 全45378source/488766ordered JSON/兩輪977532全25schema-allfields/113COUNT+PERCENT buckets/keySEQ。8actualneg，完整三hash保持；真lateallocator以臨時2147483647 baseline/current完整snapshot比對後還原977532，fullschool150/master1restore/CHECK0。8cases用三profile各一來源列，lateempty只有2data rows，case facts已以actual saved outcome sourceRowCount核。

工具：foreign/verify-acceptance.py 限pin來源token grammar；5adversarial controls；readonly capture-db.py streaming JSONL/full25/schema/SEQ/reference。

可獨立重播canonical oracle --workdir /tmp/student-foreign-role-20261002 --phase both；fresh live readonly capture到/tmp/foreign-independent-final-live，與acceptance-facts afterSnapshots及original-full-schools/master-snapshot sha比對。SQLCMDPASSWORD用既有credential secret環境，勿輸出。亦核overflow-baseline/current三hash實檔（已archive）；refs未formal，NOT_RUN保持。

Hooks：git diff --cached --check與SQL/secret安全子集合PASS；Linux全legacy.NET48 hook無Microsoft.WebApplication.targets，沿已批准 Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md 每process core.hooksPath override，不改永久config，不宣稱全legacy/remoteCI。

偏差：原migration非負/臆定text20/ORDER/未界限count/unchecked seq的錯誤修正依legacy與實際schema；mixedstructural-first已contract0.5明示。保Year有號，optional policy/原sourceformat/原Readall/ports/schema/targettext 不NFKC或truncate。Reader原PadOrTrim保留，實檔structural用emptyprofile，直接Stage六shortposition案例保持。

請落 plan/reviews/migration-batch-closeout/2026-10-02-foreign-role-second-agent-review.md 簡明最終PASS/findings/evidence/限制，更新您architecture essentialwarning一句為62既有+1已修。若無阻擋，先implcommit、另progresscommit（23/3）才進STUDB，temp不stage。
