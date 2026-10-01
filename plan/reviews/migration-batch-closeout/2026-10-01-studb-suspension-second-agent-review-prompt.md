# STUDB suspension final review

按migration-batch-closeout独立review。Legacy FrmStudbFllowUpOfStudentStatus/model/Public.GetHeipEduSystemIdByName與stagedruntime、sourcefacts／contract／QA已核對。Source631／13cells／113YEAR追蹤114semester，requestexplicit113metadata，no syntheticyearcolumn；strict8signedInt32、不fallback0。真正lookupSYS_HEIP exactname unsortednoActive，emptyunknowndegree／unavailablefailstop。

Production17欄noidentityRPTSEQPK，legacy每批autoIncrement0会collide，事前contract/QA核准沿用existingSEQ_RPT transactionportcorrectcontinuity，不新增engine/allocator/helper。SYSHEIP8name userauthorizedsimfixture onlybootstrapconfig+postschemaseed，runtime沒有mock分支。

本批驗證：unit17／integration3／functional4紅燈後填充，freshRoslyn9checksPASS才CLI642/642（411/41/179/11），Python73/73、build0error。真實source631→normalized631→JSON631→兩輪1262，17schema／NVARCHAR24bytes／8buckets／1893subtotal／Seq1262，JSON無DB。Actualcontainer強制CHECK ACTIVE=Y讓newNrowsBulk失敗，error exit2且target/SEQ皆维持1262、finallydropconstraint。newreferenceoracle讀actualUni/degree snapshotkeys，mode simulatedfixtureexact／formalNOT_RUN，degree缺項formalINCOMPLETE。全部parityfacts位於studb-suspension-status packet。

stageddiffcheckPASS；rootlegacyhookLinux既有環境範圍限制COE，SQL／secret本批獨立檢查，不宣稱legacyfullsolution／remoteCI；raw/temp/credentials未stage。請finding先列、逐stage職責與新舊numeric／schema／lookup／failureboundary查核；無finding則明示PASS與正式reference尚未驗證限制。結果寫同名second-agent-review.md。

精確staged檔案：

- Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md
- src/cli/config/student-normalization.headers.json
- src/cli/docs/contracts/CHANGELOG.md
- src/cli/docs/contracts/narratives/student-studb-suspension-status.md
- src/cli/docs/contracts/student-studb-suspension-status.contract.yaml
- src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/schema-probe/Program.cs
- src/cli/docs/student/report-migration/handoff.md
- src/cli/docs/student/report-migration/migration-sequence-2026-10-01.md
- src/cli/docs/student/report-migration/studb-suspension-status/acceptance-evidence.md
- src/cli/docs/student/report-migration/studb-suspension-status/acceptance-facts.json
- src/cli/docs/student/report-migration/studb-suspension-status/architecture-facts-2026-10-01.json
- src/cli/docs/student/report-migration/studb-suspension-status/architecture-review.md
- src/cli/docs/student/report-migration/studb-suspension-status/bootstrap-facts.json
- src/cli/docs/student/report-migration/studb-suspension-status/datatable-model-schema.json
- src/cli/docs/student/report-migration/studb-suspension-status/real-reference-replay.md
- src/cli/docs/student/report-migration/studb-suspension-status/reverse-and-gates.md
- src/cli/docs/student/report-migration/studb-suspension-status/review-process.md
- src/cli/docs/student/report-migration/studb-suspension-status/sequential-ledger.json
- src/cli/docs/student/report-migration/studb-suspension-status/simulated-education-system-reference.json
- src/cli/docs/student/report-migration/studb-suspension-status/source-facts.json
- src/cli/docs/student/report-migration/studb-suspension-status/test-design.md
- src/cli/docs/student/report-migration/studb-suspension-status/test-facts.json
- src/cli/docs/student/report-migration/studb-suspension-status/verify-architecture.py
- src/cli/docs/student/report-migration/student-migration-checklist.md
- src/cli/docs/student/report-migration/worklog.md
- src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudbSuspensionCommand.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonStudbSuspensionPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlStudbSuspensionPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StudbSuspensionDataModel.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/StudbSuspensionDataTable.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Program.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Queries/StudbSuspensionReferenceQueryService.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbSuspensionImporter.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbSuspensionPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbSuspensionSeedPipeline.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/StudbSuspensionSeedPipelineSupport.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/StudbSuspensionContracts.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/StudbSuspensionCommandTests.cs
- src/cli/tests/IPWeb.AccountingImport.IntegrationTests/StudbSuspensionImporterTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/StudbSuspensionTests.cs
- src/cli/tests/python/test_verify_studb_suspension_acceptance.py
- src/cli/tools/verify_studb_suspension_mssql_acceptance.py
