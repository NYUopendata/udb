# 校10／11 修訂覆核

請覆核四來源分流、明細彙總、來源 manifest 與正式 identity／unique constraint 相容性，確認重複整批拒絕、交易回滾及資料保持。

Legacy：ImportExcel 的 FrmSirdAssistancesForStudent.cs；runtime：SirdAssistancesForStudentPipelineStages／SqlSirdAssistancesForStudentPersistence。刻意差異以契約0.4及 correction-contract 為準：sector不再MOE、校內住宿優惠D、明細聚合、identity與SEQ分離、重複拒絕。

驗證：56新.NET assertion RED＋1 control、14Python RED；5專案2921pass/1skip、Python524pass、Roslyn33/7/427/0；四原件完整1700筆、lateCHECK+retry+duplicate/mixed/empty。Root A–E 證據在封存 root-gate-review.json 及獨立原件 oracle／live readback。

本批檔案（封存manifest及review/worklog產物另外納入）：

- src/cli/docs/contracts/narratives/student-sird-assistances-for-student.md
- src/cli/docs/contracts/student-sird-assistances-for-student.contract.yaml
- src/cli/docs/school/report-migration/school-migration-checklist.md
- src/cli/docs/school/report-migration/school-migration-checklist.yaml
- src/cli/docs/school/report-migration/sird-assistances-for-student/README.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/expected-graph.json
- src/cli/docs/school/report-migration/sird-assistances-for-student/observed-graph.json
- src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdAssistancesForStudentCommand.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonSirdAssistancesForStudentPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlSirdAssistancesForStudentPersistence.cs
- src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs
- src/cli/src/IPWeb.AccountingImport.Contracts/Student/SirdAssistancesForStudentContracts.cs
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdAssistancesForStudentMoeCommandTests.cs
- src/cli/tests/IPWeb.AccountingImport.IntegrationTests/SirdAssistancesForStudentMoeTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentRoleTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentSchemaGuardTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentTests.cs
- src/cli/tests/python/test_normalize_sird_assistances_for_student.py
- src/cli/tools/excel/normalize_sird_assistances_for_student.py
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-acceptance-2026-10-06.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-acceptance-receipt.json
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-behavior-red-2026-10-06.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-c-review-2026-10-06.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-contract-2026-10-06.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/correction-gate-d-plan-2026-10-06.md
- src/cli/docs/school/report-migration/sird-assistances-for-student/formal-schema-projection-2026-10-06.json
- src/cli/docs/school/report-migration/sird-assistances-for-student/root-independent-correction-review.json
- src/cli/docs/school/report-migration/worklog-2026-10-06-school1011-correction.md
- src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdAssistancesForStudentCorrectionManifestTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentCorrectionSqlTests.cs
- src/cli/tests/IPWeb.AccountingImport.UnitTests/SirdAssistancesForStudentCorrectionTests.cs
- src/cli/tests/python/test_assistances_correction.py
- src/cli/tools/acceptance/school_sird_assistances_correction_acceptance.py
- src/cli/docs/school/report-migration/handoff.md
