using System.Reflection;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StudentQueryStageEffectTests
{
    // 本次 Roslyn 已核對的 lookup stages；純計算 stage 不受此清單約束。
    public static IEnumerable<object[]> QueryStages()
        => new Type[]
        {
            typeof(MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage),
            typeof(MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage),
            typeof(MoePartTimeStudentAssistantApplyBusinessRulesStage),
            typeof(SirdAssistancesForStudentApplyBusinessRulesStage),
            typeof(SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage),
            typeof(SirdContinuingEducationAndExchangeStudentsStatisticsApplyBusinessRulesStage),
            typeof(SirdDelayGraduationStatisticsApplyBusinessRulesStage),
            typeof(SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage),
            typeof(SirdInternationalUniversityCooperationApplyBusinessRulesStage),
            typeof(SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage),
            typeof(SirdParticipationStatisticsApplyBusinessRulesStage),
            typeof(SirdStudySituationStatisticsApplyBusinessRulesStage),
            typeof(StatAccommodationStatusApplyBusinessRulesStage),
            typeof(StatDepartmentRegistrationRateStatisticsApplyBusinessRulesStage),
            typeof(StatDropOutStudentStatisticsApplyBusinessRulesStage),
            typeof(StatForeignStudentStatisticsApplyBusinessRulesStage),
            typeof(StatStudentRetentionRateStatisticsApplyBusinessRulesStage),
            typeof(StatStudentStatisticsApplyBusinessRulesStage),
            typeof(StatSuspendStudentStatisticsApplyBusinessRulesStage),
            typeof(StatSystemRegistrationRateStatisticsApplyBusinessRulesStage),
            typeof(StatUniversityRegistrationRateStatisticsApplyBusinessRulesStage),
            typeof(StudbDropoutApplyBusinessRulesStage),
            typeof(StudbStudentStatisticsApplyBusinessRulesStage),
            typeof(StudbSuspensionApplyBusinessRulesStage),
            typeof(StudentInternshipInstitutionApplyBusinessRulesStage),
            typeof(StudentInternshipSituationApplyBusinessRulesStage),
        }.Select(static type => new object[] { type });

    /// <summary>技術 guard：已核對有外部 readonly lookup 的學生 rules stage 必須宣告 Effect。</summary>
    [Theory]
    [MemberData(nameof(QueryStages))]
    public void Student_readonly_query_stages_declare_effect(Type stage)
    {
        var attribute = stage.GetCustomAttribute<StageAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal("ApplyBusinessRules", attribute.Name);
        Assert.Equal(StageBoundary.Effect, attribute.Boundary);
    }
}
