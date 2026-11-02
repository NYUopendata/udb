# 共用查詢直接與間接使用者

以下37個Command經LegacyUniversityKeyResolver使用GetUniversityKey；同一Command可能含多種來源profile，不把profile重算為獨立入口。

```
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/BalanceOfPaymentsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/BalanceSheetCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/CashFlowsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/FinancialSituationCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoePartTimeStudentAssistantAvgSalaryCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoePartTimeStudentAssistantCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoePartTimeStudentAssistantImplementationCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/PrivateAllIncomesCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/PrivateCapitalExpenditureCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/PrivateCurrentExpenditureCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/RelatedRatioCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdAssistancesForStudentCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdContinuingEducationAndExchangeStudentsStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdDelayGraduationStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdGraudatedMasterAndDoctorateThesisCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdInternationalUniversityCooperationCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdJointDualDegreeStudentsStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdParticipationStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdStudySituationStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatAccommodationStatusCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatDepartmentRegistrationRateStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatDropOutStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatForeignStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatStudentRetentionRateStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatSuspendStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatSystemRegistrationRateStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatUniversityRegistrationRateStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudbDropoutCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudbStudentStatisticsCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudbSuspensionCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudentInternshipInstitutionCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StudentInternshipSituationCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TeacherTeachingRatioCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TuitionsFeesIncomeCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/WebAddressCommand.cs
```

直接GetUniversityKey：IndustryResearchReadSourceStage（研1）、IntellectualPropertyReadSourceStage（研4）；AcademicExchangeReadSourceStage為未提交dirty，僅自然受共享方法影響、不納本批。合計39已提交＋1dirty。

exact-ID保留不改：InstitutionalEvaluationUniversityKeyResolver、TeacherResearchSponsorReadSourceStage（研5）。

缺校策略與授權界線見contract narrative；沒有替換任何Command或stage接線。
