# STUDB dropout final review

按migration-batch-closeout独立review。Legacy FrmStudbFllowUpOfDropOutStudent/model/Public.GetHeipEduSystemIdByName與stagedruntime、sourcefacts／contract／QA已核對。Source633／13cells／113YEAR追蹤114semester，requestexplicit113metadata，no syntheticyearcolumn；strict8signedInt32、不fallback0。真正lookupSYS_HEIP exactname unsortednoActive，emptyunknowndegree／unavailablefailstop。

Production17欄noidentityRPTSEQPK，legacy每批autoIncrement0会collide，事前contract/QA核准沿用existingSEQ_RPT transactionportcorrectcontinuity，不新增engine/allocator/helper。SYSHEIP8name userauthorizedsimfixture onlybootstrapconfig+postschemaseed，runtime沒有mock分支。

本批驗證：unit17／integration3／functional4紅燈後填充，freshRoslyn9checksPASS才CLI666 core/666（428/44/183/11）＋analyzer9，Python78/78、build0error。真實source633→normalized633→JSON633→兩輪1266，17schema／NVARCHAR24bytes／8buckets／1899subtotal／Seq1266，JSON無DB。Actualcontainer強制CHECK ACTIVE=Y讓newNrowsBulk失敗，error exit2且target/SEQ皆维持1266、finallydropconstraint。newreferenceoracle讀actualUni/degree snapshotkeys，mode simulatedfixtureexact／formalNOT_RUN，degree缺項formalINCOMPLETE。全部parityfacts位於studb-dropout-status packet。

stageddiffcheckPASS；rootlegacyhookLinux既有環境範圍限制COE，SQL／secret本批獨立檢查，不宣稱legacyfullsolution／remoteCI；raw/temp/credentials未stage。請finding先列、逐stage職責與新舊numeric／schema／lookup／failureboundary查核；無finding則明示PASS與正式reference尚未驗證限制。結果寫同名second-agent-review.md。


使用者批准退學totalheader誤植，brokenalternate由完整canonical取代；rawsha／decisionguard先驗證。初次1148缺seed零commit，真實source-derived146校list加本批bootstrap union149後coveragecomplete。

精確staged檔案：

- Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md
- plan/reviews/migration-batch-closeout/2026-10-01-studb-dropout-second-agent-review.md
- src/cli/config/student-normalization.headers.json
- src/cli/docs/contracts/CHANGELOG.md
- src/cli/docs/contracts/narratives/student-studb-dropout-status.md
- src/cli/docs/contracts/student-studb-dropout-status.contract.yaml
- src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/Program.cs
- src/cli/docs/student/report-migration/handoff.md
- src/cli/docs/student/report-migration/migration-sequence-2026-10-01.md
- src/cli/docs/student/report-migration/studb-dropout-status/acceptance-evidence.md
- src/cli/docs/student/report-migration/studb-dropout-status/acceptance-facts.json
- src/cli/docs/student/report-migration/studb-dropout-status/architecture-facts-2026-10-01.json
- src/cli/docs/student/report-migration/studb-dropout-status/architecture-review.md
- src/cli/docs/student/report-migration/studb-dropout-status/bootstrap-facts.json
- src/cli/docs/student/report-migration/studb-dropout-status/datatable-model-schema.json
- src/cli/docs/student/report-migration/studb-dropout-status/real-reference-replay.md
- src/cli/docs/student/report-migration/studb-dropout-status/reverse-and-gates.md
- src/cli/docs/student/report-migration/studb-dropout-status/review-process.md
- src/cli/docs/student/report-migration/studb-dropout-status/sequential-ledger.json
- src/cli/docs/student/report-migration/studb-dropout-status/simulated-education-system-reference.json
- src/cli/docs/student/report-migration/studb-dropout-status/source-and-entry-decision.md
- src/cli/docs/student/report-migration/studb-dropout-status/source-facts.json
- src/cli/docs/student/report-migration/studb-dropout-status/test-design.md
- src/cli/docs/student/report-migration/studb-dropout-status/test-facts.json
- src/cli/docs/student/report-migration/studb-dropout-status/verify-architecture.py
- src/cli/docs/student/report-migration/student-migration-checklist.md
- src/cli/docs/student/report-migration/worklog.md
- src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudbDropoutCommand.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonStudbDropoutPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStudbDropoutPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StudbDropoutDataModel.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StudbDropoutDataTable.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Program.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbDropoutImporter.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbDropoutPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbDropoutSeedPipeline.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbDropoutSeedPipelineSupport.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/StudbDropoutContracts.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/StudbDropoutCommandTests.cs
- src/cli/tests/IPWeb.AccountingImport.IntegrationTests/StudbDropoutImporterTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StudbDropoutTests.cs
- src/cli/tests/python/test_verify_studb_dropout_acceptance.py
- src/cli/tools/verify_studb_dropout_mssql_acceptance.py
