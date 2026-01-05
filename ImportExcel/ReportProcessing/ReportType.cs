using System.ComponentModel;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Defines all supported report types in the system.
    /// Each enum value maps to a specific report processor implementation.
    /// </summary>
    public enum ReportType
    {
        [Description("MOE_TUITION_FEE_STANDARD")]
        MoeTuitionFeeStandard,

        [Description("TuitionAndMiscellaneousFeesExemption")]
        TuitionAndMiscellaneousFeesExemption,

        [Description("SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS")]
        SirdJointDualDegreeStudentsStatistics,

        [Description("SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION")]
        SirdInternationalUniversityCooperation,

        [Description("SIRD_STUDY_SITUATION_STATISTICS")]
        SirdStudySituationStatistics,

        [Description("SIRD_DELAY_GRADUATION_STATISTICS")]
        SirdDelayGraduationStatistics,

        [Description("SIRD_ACCOMMODATION_STATUS")]
        SirdAccommodationStatus,

        [Description("SIRD_ASSISTANCES_FOR_STUDENT")]
        SirdAssistancesForStudent,

        [Description("SIRD_EMPLOYMENT_COUNSELOR")]
        SirdEmploymentCounselor,

        [Description("SIRD_TEACHER_STATISTICS")]
        SirdTeacherStatistics,

        [Description("SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS")]
        SirdContinuingEducationAndExchangeStudentsStatistics,

        [Description("MemberOfTheBoardRelativeByBlood")]
        MemberOfTheBoardRelativeByBlood,

        [Description("SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT")]
        SirdIndustryCooperativeResearchProject,

        [Description("SIRD_RESEARCH_AUTHORIZATION_STATISTICS")]
        SirdResearchAuthorizationStatistics,

        [Description("SIRD_INTELLECTUAL_PROPERTY_STATISTICS")]
        SirdIntellectualPropertyStatistics,

        [Description("SIRD_TEACHER_RESEARCH_SPONSOR")]
        SirdTeacherResearchSponsor,

        [Description("SIRD_COMPULSORY_COURSE_CREDITS")]
        SirdCompulsoryCourseCredits,

        [Description("SIRD_GRADUATE_CREDIT_STRUCTURE")]
        SirdGraduateCreditStructure,

        [Description("SirdFreshmanSourceStatistics")]
        SirdFreshmanSourceStatistics,

        [Description("UniversityUserUpdate")]
        UniversityUserUpdate,

        [Description("UniversityContactNotification")]
        UniversityContactNotification,

        [Description("StudbFllowUpOfStudentStatus")]
        StudbFllowUpOfStudentStatus,

        [Description("StudbFllowUpOfDropOutStudent")]
        StudbFllowUpOfDropOutStudent,

        [Description("StudbStudentStatistics")]
        StudbStudentStatistics,

        [Description("RegularTeacherReducingTeachingHours")]
        RegularTeacherReducingTeachingHours,

        [Description("SirdParticipationStatisticscs")]
        SirdParticipationStatisticscs,

        [Description("SirdUniversityOutsideTeachingStaffPayAndRate")]
        SirdUniversityOutsideTeachingStaffPayAndRate,

        [Description("SirdUniversityOutsideTechnicianPayAndRate")]
        SirdUniversityOutsideTechnicianPayAndRate,

        [Description("StatUniversityTeacherType")]
        StatUniversityTeacherType,

        [Description("SirdUniversityOutsideTeacherAndRate")]
        SirdUniversityOutsideTeacherAndRate,

        [Description("SirdUniversityUnqualifiedAcadDirector")]
        SirdUniversityUnqualifiedAcadDirector,

        [Description("MoePartTimeTeacherEmploymentSituation")]
        MoePartTimeTeacherEmploymentSituation,

        [Description("SirdUniversityRegularResearchers")]
        SirdUniversityRegularResearchers,

        [Description("SirdFullTeacherAndForeignExpertAcadExchange")]
        SirdFullTeacherAndForeignExpertAcadExchange,

        [Description("SirdInternationalAndCorssStraitSeminar")]
        SirdInternationalAndCorssStraitSeminar,

        [Description("RegularTeacherTeachingHoursGreaterThanRules")]
        RegularTeacherTeachingHoursGreaterThanRules,

        [Description("SirdRegularTeacherActivities")]
        SirdRegularTeacherActivities,

        [Description("SirdRegularTeacherPromotionStatistics")]
        SirdRegularTeacherPromotionStatistics,

        [Description("SirdPartTimeTeacherHourlyFare")]
        SirdPartTimeTeacherHourlyFare,

        [Description("SirdFullTimeTeacherArrears")]
        SirdFullTimeTeacherArrears,

        [Description("SirdDirectorAndSupervisorList")]
        SirdDirectorAndSupervisorList,

        [Description("SirdOpenDataWebSiteList")]
        SirdOpenDataWebSiteList,

        [Description("SirdSchoolFeesChargesStandards")]
        SirdSchoolFeesChargesStandards,

        [Description("ForeignLanguageTeacherAndStudent")]
        ForeignLanguageTeacherAndStudent,

        [Description("SirdInternationalUniversityCollaboration")]
        SirdInternationalUniversityCollaboration,

        [Description("SirdStudentOutSideSchoolTraining")]
        SirdStudentOutSideSchoolTraining,

        [Description("StudentInternshipInstitution")]
        StudentInternshipInstitution,

        [Description("SirdStudentCounselingAndGuidance")]
        SirdStudentCounselingAndGuidance,

        [Description("SirdCollegeGrandPeopleStatisticsAndDegreeInfo")]
        SirdCollegeGrandPeopleStatisticsAndDegreeInfo,

        [Description("SirdGraudatedMasterAndDoctorateThesis")]
        SirdGraudatedMasterAndDoctorateThesis,

        [Description("SirdStudyProgramingSituation")]
        SirdStudyProgramingSituation,

        [Description("PartTimeTeacherRecruitment")]
        PartTimeTeacherRecruitment,

        [Description("MoePartTimeStudentAssistant")]
        MoePartTimeStudentAssistant,

        [Description("PaymentOfAcademic")]
        PaymentOfAcademic,

        [Description("PrivateUniversityBackPay")]
        PrivateUniversityBackPay,

        [Description("WorkingAfterRetirement")]
        WorkingAfterRetirement,

        [Description("StatTeacherTeachingRatio")]
        StatTeacherTeachingRatio,

        [Description("MoePartTimeStudentAssistantImplementation")]
        MoePartTimeStudentAssistantImplementation,

        [Description("StudentInternshipSituation")]
        StudentInternshipSituation,

        [Description("MoePartTimeStudentAssistantAvgSalary")]
        MoePartTimeStudentAssistantAvgSalary,

        [Description("StatStudentRetentionRateStatistics")]
        StatStudentRetentionRateStatistics,

        [Description("PartTimeTeacherNotRehireReason")]
        PartTimeTeacherNotRehireReason,

        [Description("MoeNonRegularTeacherAvgSalary")]
        MoeNonRegularTeacherAvgSalary,

        [Description("MoeNonRegularTeacherStatistics")]
        MoeNonRegularTeacherStatistics,

        [Description("StatStudentRetentionRate")]
        StatStudentRetentionRate,

        [Description("StatUniversityTeacherStudentRatio")]
        StatUniversityTeacherStudentRatio,

        [Description("RegularTeacherTeachingHours")]
        RegularTeacherTeachingHours,

        [Description("MoeLectureInfo")]
        MoeLectureInfo,

        [Description("UlistErrorExport")]
        UlistErrorExport,

        [Description("UlistWebAddressExport")]
        UlistWebAddressExport,

        [Description("MOE_TUITION_REMISSION")]
        MoeTuitionRemission,

        [Description("STAT_STUDENT_STATISTICS")]
        StatStudentStatistics,

        [Description("STAT_FOREIGN_STUDENT_STATISTICS")]
        StatForeignStudentStatistics,

        [Description("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS")]
        StatDepartmentRegistrationRateStatistics,

        [Description("STAT_SYSTEM_REGISTRATION_RATE_STATISTICS")]
        StatSystemRegistrationRateStatistics,

        [Description("STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS")]
        StatUniversityRegistrationRateStatistics,

        [Description("SirdSpinOutAndCooperative")]
        SirdSpinOutAndCooperative,

        [Description("STAT_SUSPEND_STUDENT_STATISTICS")]
        StatSuspendStudentStatistics,

        [Description("STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS")]
        StatUniversitySuspendStudentStatistics,

        [Description("STAT_DROP_OUT_STUDENT_STATISTICS")]
        StatDropOutStudentStatistics,

        [Description("STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS")]
        StatUniversityDropOutStudentStatistics,

        [Description("STAT_UNIVERSITY_TEACHER_STATISTICS")]
        StatUniversityTeacherStatistics,

        [Description("StatTeacherIntegation")]
        StatTeacherIntegation,

        [Description("StatTeacherSerialNumber")]
        StatTeacherSerialNumber,

        [Description("STAT_TEACHER_STATISTICS")]
        StatTeacherStatistics,

        [Description("STAT_FOREIGN_TEACHER_STATISTICS")]
        StatForeignTeacherStatistics,

        [Description("STAT_REGULAR_TEACHER_GROWTH_RATE")]
        StatRegularTeacherGrowthRate,

        [Description("STAT_ACCOMMODATION_STATUS")]
        StatAccommodationStatus,

        [Description("STAT_UNIVERSITY_LIBEARY")]
        StatUniversityLibeary,

        [Description("STAT_UNIVERSITY_LIBEARY_AVG_FEE")]
        StatUniversityLibearyAvgFee,

        [Description("STAT_UNIVERSITY_AREA_OF_LAND")]
        StatUniversityAreaOfLand,

        [Description("ACCOUNTING_CASH_FLOWS_STATEMENT")]
        AccountingCashFlowsStatement,

        [Description("ACCOUNTING_TUITIONS_FEES_INCOME")]
        AccountingTuitionsFeesIncome,

        [Description("ACCOUNTING_BALANCE_SHEET")]
        AccountingBalanceSheet,

        [Description("ACCOUNTING_PRIVATE_ALL_INCOMES")]
        AccountingPrivateAllIncomes,

        [Description("ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE")]
        AccountingPrivateCurrentExpenditure,

        [Description("ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE")]
        AccountingPrivateCapitalExpenditure,

        [Description("ACCOUNTING_WEB_ADDRESS")]
        AccountingWebAddress,

        [Description("ACCOUNTING_RELATED_RATIO")]
        AccountingRelatedRatio,

        [Description("ACCOUNTING_FINANCIAL_SITUATION")]
        AccountingFinancialSituation,

        [Description("ACCOUNTING_FINANCIAL_RATIO")]
        AccountingFinancialRatio,

        [Description("ACCOUNTING_BALANCE_OF_PAYMENTS")]
        AccountingBalanceOfPayments,

        [Description("InstituionalEvaluation")]
        InstituionalEvaluation,

        [Description("StatISCED_F")]
        StatISCED_F,

        [Description("STAT_ISCED_MTL")]
        StatISCED_MTL,

        [Description("SBR_FTS")]
        SBR_FTS,

        [Description("QS1")]
        QS1,

        [Description("QB")]
        QB,

        [Description("GemBoxBook")]
        GemBoxBook,

        [Description("QI")]
        QI,

        [Description("QSC")]
        QSC,

        [Description("QTI")]
        QTI,

        [Description("QTIED")]
        QTIED,

        [Description("SYS_B_POSTAL_CODE")]
        SysB_PostalCode,

        [Description("HRSSV1")]
        HRSSV1,

        [Description("HRS14")]
        HRS14,

        [Description("HRS1")]
        HRS1,

        [Description("HRS2")]
        HRS2,

        [Description("HRS3")]
        HRS3,

        [Description("HRS4")]
        HRS4,

        [Description("HRS8D")]
        HRS8D,

        [Description("HRS14_1")]
        HRS14_1,

        [Description("HRS14_2")]
        HRS14_2,

        [Description("HRSC1")]
        HRSC1,

        [Description("HRSC2")]
        HRSC2,

        [Description("HRR2")]
        HRR2,

        [Description("HRR3")]
        HRR3,

        [Description("HRR7")]
        HRR7,

        [Description("HRR8")]
        HRR8,

        [Description("HRR9")]
        HRR9,

        [Description("HRR10")]
        HRR10,

        [Description("HRR11")]
        HRR11,

        [Description("HRR12")]
        HRR12,

        [Description("HRR13")]
        HRR13,

        [Description("HRR14")]
        HRR14,

        [Description("HRR15")]
        HRR15,

        [Description("HRR16")]
        HRR16,

        [Description("HRF1")]
        HRF1,

        [Description("HRF8")]
        HRF8
    }
}
