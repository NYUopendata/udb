# MOE 學17／18／19 final closeout independent review

依migration-batch-closeout／sharedSOP1.19.0，review-only，不改runtime／重建DB／commit。查staged bytes及下列44個本批檔案；不可用type名稱、wrapper候選或7bindings單獨裁決全部業務roles。現有design／architecture review PASS，oracle工具review待final核；當前22open，只有本批complete後其餘19。

## 範圍

Rules source grain＋typedRuledRows（學18 immutable五Metrics、學19ReadOnlyDictionary12 sourcecounts），Shape原2／5／12target及tokens／order／zeros，Preparetechnical。Report-onlyparser private在Apply，salaryGeneratedRegex合併partial stage，必要headerbuilder留兩format consumers。既有university port／SQLpredicate／Seed編排未改。學18approveddecimalbounds在原round後診斷與原row／field；三SQLoffset加法checked，保留原MAX SQL與same txnSEQ；學17COUNT只infra int?＋DBNull對齊canonicalnullableDDL，business仍requiredint。

## Evidence

- 正式compiledred62（17assertfail45controls），无compileerror；expanded74unit／22functionalPASS。
- freshRoslyn /tmp/student-moe-assistant-role-20261001/{before,after}-execution.json／role-facts.json及input compiled source hashes；26/182、3compilation0errors、wrapper12→9；main accounting control仍/tmp/ipweb-roslyn-audit/main-execution-raw.json，code unchanged。
- gate后 /tmp/moe-full-cli.log 890（606/46/192/37/9）、moe-full-python.log96、moe-full-build.log0warnings/errors。独立6oracle regressions /tmp/moe-oracle-regressions.logPASS。
- 六profile realraw lexical7/20/18全部cells＋before/afterwholeplan source-independent exact；3 rawSHA與historic契約不同，source-manifests.json pin並保留historical。
- /tmp/student-moe-assistant-role-20261001/{headcount,implementation,salary} contain before/after plans/outcomes/fullDBexports/reference snapshots/schema probes/actualschemas/negative outcomes與hash。三isolatedDB IPWEB_MOE_{HEADCOUNT,IMPLEMENTATION,SALARY}_ROLES_20261001 live14336sa，credentialfile /tmp/ipweb-foreign-sop-20261001/credentials.json 僅env注入，不能print/passargv。
- Headcurrentaccepted74+73→294/run，two588/SEQ588；implementation74+73→735/run，two1470/SEQ1470（TVEDBnormalized74含yearonlyaggregate）；salary888+804→20304/run，two40608/SEQ40608。3tablecanonicalDDL／models／DataTables／actualSQL13/16/15欄，exactSQLtype/Unicodecapacity/precision/scale/nullability。
- ActualCK_MOE_ROLE_BULK_FAIL failure，SEQ與target共同rollback；missing0001school1/1/12 issues，無Shape/Prepare/Commit；negative完整DB＋metadata＋schema SHA前後same，constraints／ACTIVE已還原。請獨立live verify counts/SEQ與noresiduals，重跑三oracle只readonly。

## Commands／已知邊界

`python src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/verify-acceptance.py --kind <headcount|implementation|salary> --workdir /tmp/student-moe-assistant-role-20261001`

`python -m unittest src/cli/tests/python/test_moe_assistant_acceptance_oracle.py -v`

初次bootstrap缺baselineperiod、SchemaProbe缺既有AuditCliProject導致舊no-build COUNTnonnull被oracle攔下：review-process透明記，未簽不完整PASS；probe補cleanmirror後0warnings/errors、head已完成DB保留readonly核，全部source/DBfinalPASS。TRX_DATE真實DB只驗format，固定clock值existingunitcontrol；fixture來源衍生正式reference NOT_RUN，後正式SQL新庫同source無runtime mock。Linuxrootlegacyhook既有COE批准範圍例外；cachedwhitespace／原SQL＋secretchecksPASS，不改sharedhook，不宣稱remoteCI。temp/sourceXLSX/configcredentials未stage。

## Staged files

- plan/reviews/migration-batch-closeout/2026-10-01-moe-assistant-role-architecture-review.md
- plan/reviews/migration-batch-closeout/2026-10-01-moe-assistant-role-design-review.md
- src/cli/docs/contracts/CHANGELOG.md
- src/cli/docs/contracts/narratives/student-moe-part-time-student-assistant-avg-salary.md
- src/cli/docs/contracts/narratives/student-moe-part-time-student-assistant-implementation.md
- src/cli/docs/contracts/narratives/student-moe-part-time-student-assistant.md
- src/cli/docs/contracts/student-moe-part-time-student-assistant-avg-salary.contract.yaml
- src/cli/docs/contracts/student-moe-part-time-student-assistant-implementation.contract.yaml
- src/cli/docs/contracts/student-moe-part-time-student-assistant.contract.yaml
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/README.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/acceptance-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/after-architecture-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/before-architecture-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/capture-db.py
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/compiled-red.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/contract-qa.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/review-process.md
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/schema-facts.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/source-manifests.json
- src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/verify-acceptance.py
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/MoePartTimeStudentAssistantDataModel.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/MoePartTimeStudentAssistantDataTable.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlMoePartTimeStudentAssistantAvgSalaryPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlMoePartTimeStudentAssistantImplementationPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlMoePartTimeStudentAssistantPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantAvgSalaryPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantAvgSalaryValueParser.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantImplementationPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantImplementationValueParser.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/MoePartTimeStudentAssistantValueParser.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/MoePartTimeStudentAssistantAvgSalaryContracts.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/MoePartTimeStudentAssistantContracts.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/MoePartTimeStudentAssistantImplementationContracts.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/MoePartTimeStudentAssistantAvgSalaryImporterFunctionalTests.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/MoePartTimeStudentAssistantImplementationImporterFunctionalTests.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/MoePartTimeStudentAssistantImporterFunctionalTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantAvgSalaryRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantAvgSalaryTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantImplementationRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantImplementationTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/MoePartTimeStudentAssistantTests.cs
- src/cli/tests/python/test_moe_assistant_acceptance_oracle.py

請將final verdict/findings寫2026-10-01-moe-assistant-role-second-agent-review.md；有缺口先finding，fullSOP未完成不可簽。
