using IPWeb.ReportImport.Cli.CommandLine;

if (args.Length == 0 || args[0] is "--help" or "-h" or "help")
{
    Console.Out.WriteLine("Usage: ipweb-import <command> <action> [options]");
    Console.Out.WriteLine("每個表冊命令可加 --help 查看該命令的匯入格式。未知命令會回報錯誤，不會改走其他表冊。");
    Console.Out.WriteLine("Example: ipweb-import student-stat-foreign-student-statistics --help");
    return 0;
}

if (args.Contains("--source", StringComparer.Ordinal) && args[0] is
    "teacher-employment-counselor" or "teacher-basic-teach-hours" or
    "teacher-actual-more-than-basic-hours" or "teacher-reducing-teaching-hours")
    return CurrentTeacherPeriodImportCommand.Run(args, Console.Out, Console.Error);

// 教9、教14～教18 人事處當期來源（契約 teacher-personnel-current-moe）；不帶 --source 時仍走 114 核准命令。
if (args.Contains("--source", StringComparer.Ordinal) && args.Length > 0
    && CurrentPersonnelTeacherImportCommand.Commands.Contains(args[0]))
    return CurrentPersonnelTeacherImportCommand.Run(args, Console.Out, Console.Error);

// 教1（教師系列）、教5、教6 統計處當期來源（契約 teacher-stat-current）；不帶 --source 時仍走 114 核准命令。
if (args.Contains("--source", StringComparer.Ordinal) && args.Length > 0
    && CurrentStatTeacherImportCommand.Commands.Contains(args[0]))
    return CurrentStatTeacherImportCommand.Run(args, Console.Out, Console.Error);

return args.Length > 0 && args[0] == TeacherProfessionalCounselorCommand.Name
    ? TeacherProfessionalCounselorCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-private-university-back-pay"
    ? TeacherPrivateUniversityBackPayCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-actual-more-than-basic-hours"
    ? TeacherActualMoreThanBasicHoursCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-reducing-teaching-hours"
    ? TeacherReducingTeachingHoursCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-basic-teach-hours"
    ? TeacherBasicTeachHoursCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-academic-research-adjustment"
    ? TeacherAcademicResearchAdjustmentCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-part-time-recruitment"
    ? TeacherPartTimeRecruitmentCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-part-time-not-rehire-reasons"
    ? TeacherPartTimeNotRehireReasonsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-working-after-retirement"
    ? TeacherWorkingAfterRetirementCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-part-time-hourly-fare"
    ? TeacherPartTimeHourlyFareCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-unqualified-acad-director"
    ? TeacherUnqualifiedAcadDirectorCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-nonregular-count"
    ? TeacherNonRegularCountCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-nonregular-salary"
    ? TeacherNonRegularSalaryCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-private-inside-salary"
    ? TeacherPrivateInsideSalaryCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == StatUniversityAreaOfLandCommand.Name
    ? StatUniversityAreaOfLandCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == StatUniversityLibearyAvgFeeCommand.Name
    ? StatUniversityLibearyAvgFeeCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == MemberOfTheBoardRelativesByBloodCommand.Name
    ? MemberOfTheBoardRelativesByBloodCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == ForeignLanguageTeacherAndStudentCommand.Name
    ? ForeignLanguageTeacherAndStudentCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == SirdOpenDataWebsiteListCommand.Name
    ? SirdOpenDataWebsiteListCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == SirdDirectorAndSupervisorListCommand.Name
    ? SirdDirectorAndSupervisorListCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == MoeTuitionAndMiscellaneousFeesExemptionCommand.Name
    ? MoeTuitionAndMiscellaneousFeesExemptionCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == StatUniversityLibearyCommand.Name
    ? StatUniversityLibearyCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == MoeLectureInfoCommand.Name
    ? MoeLectureInfoCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == GraduateCreditStructureCommand.Name
    ? GraduateCreditStructureCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == CompulsoryCourseCreditsCommand.Name
    ? CompulsoryCourseCreditsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == MoeTuitionFeeStandardCommand.Name
    ? MoeTuitionFeeStandardCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "school-fees-charges-standards"
    ? SchoolFeesCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == ResearchAuthorizationCommand.Name
    ? ResearchAuthorizationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == CooperativeCommand.Name
    ? CooperativeCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == SpinOutCommand.Name
    ? SpinOutCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == TeacherResearchSponsorCommand.Name
    ? TeacherResearchSponsorCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == IntellectualPropertyCommand.Name
    ? IntellectualPropertyCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "research-industry-cooperative-research-project"
    ? IndustryResearchCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "related-ratio"
    ? RelatedRatioCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-employment-counselor"
        ? TeacherEmploymentCounselorCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-promotion"
        ? TeacherPromotionCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-growth-rate"
        ? TeacherGrowthRateCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-student-ratio"
        ? TeacherStudentRatioCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-class-hour"
        ? TeacherClassHourCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "teacher-stat-teacher-integration"
        ? StatTeacherIntegrationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-student-statistics"
        ? StatStudentStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-foreign-student-statistics"
        ? StatForeignStudentStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-department-registration-rate-statistics"
       ? StatDepartmentRegistrationRateStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-system-registration-rate-statistics"
       ? StatSystemRegistrationRateStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-university-registration-rate-statistics"
       ? StatUniversityRegistrationRateStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-suspend-student-statistics"
       ? StatSuspendStudentStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-drop-out-student-statistics"
       ? StatDropOutStudentStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-student-retention-rate-statistics"
       ? StatStudentRetentionRateStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-moe-part-time-student-assistant"
       ? MoePartTimeStudentAssistantCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-moe-part-time-student-assistant-implementation"
        ? MoePartTimeStudentAssistantImplementationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-moe-part-time-student-assistant-avg-salary"
        ? MoePartTimeStudentAssistantAvgSalaryCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-participation-statistics"
        ? SirdParticipationStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-college-grand-people-statistics-and-degree-info"
        ? SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-graudated-master-and-doctorate-thesis"
        ? SirdGraudatedMasterAndDoctorateThesisCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-continuing-education-and-exchange-students-statistics"
        ? SirdContinuingEducationAndExchangeStudentsStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-joint-dual-degree-students-statistics"
        ? SirdJointDualDegreeStudentsStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-studb-student-statistics"
        ? StudbStudentStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-studb-dropout-status"
        ? StudbDropoutCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-studb-suspension-status"
        ? StudbSuspensionCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-stat-accommodation-status"
        ? StatAccommodationStatusCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-assistances-for-student"
        ? SirdAssistancesForStudentCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-study-situation-statistics"
        ? SirdStudySituationStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-delay-graduation-statistics"
        ? SirdDelayGraduationStatisticsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-international-university-cooperation"
        ? SirdInternationalUniversityCooperationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-sird-international-university-collaboration"
        ? SirdInternationalUniversityCollaborationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "student-internship-institution"
        ? StudentInternshipInstitutionCommand.Run(args, Console.Out, Console.Error)
        : args.Length > 0 && args[0] == "student-internship-situation"
            ? StudentInternshipSituationCommand.Run(args, Console.Out, Console.Error)
        : args.Length > 0 && args[0] == "teacher-teaching-ratio"
            ? TeacherTeachingRatioCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "institutional-evaluation"
        ? InstitutionalEvaluationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "private-all-incomes"
        ? PrivateAllIncomesCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "private-current-expenditure"
        ? PrivateCurrentExpenditureCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "private-capital-expenditure"
        ? PrivateCapitalExpenditureCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "balance-of-payments"
        ? BalanceOfPaymentsCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "financial-situation"
        ? FinancialSituationCommand.Run(args, Console.Out, Console.Error)
    : args.Length > 0 && args[0] == "web-address"
        ? WebAddressCommand.Run(args, Console.Out, Console.Error)
        : args.Length > 0 && args[0] == "balance-sheet"
            ? BalanceSheetCommand.Run(args, Console.Out, Console.Error)
            : args.Length > 0 && args[0] == "tuitions-fees-income"
                ? TuitionsFeesIncomeCommand.Run(args, Console.Out, Console.Error)
                : args[0] == "cash-flows"
                    ? CashFlowsCommand.Run(args, Console.Out, Console.Error)
                    : UnknownCommand(args[0]);

static int UnknownCommand(string command)
{
    Console.Error.WriteLine($"Unknown import command: {command}");
    Console.Error.WriteLine("Use --help to see command usage.");
    return 64;
}
