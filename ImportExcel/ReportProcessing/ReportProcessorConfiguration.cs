using ImportExcel.Interface;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing.Processors;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using System;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Configuration class for registering all report processors with the factory.
    /// This centralizes processor registration and makes it easy to add new processors.
    /// </summary>
    public static class ReportProcessorConfiguration
    {
        /// <summary>
        /// Registers all report processors with the provided factory.
        /// </summary>
        /// <param name="factory">The factory to register processors with.</param>
        /// <param name="university">University query service dependency.</param>
        /// <param name="eduSystem">Education system query service dependency.</param>
        /// <param name="period">Period query service dependency.</param>
        /// <param name="agentConnection">Agent connection dependency.</param>
        /// <param name="sysSequence">System sequence service dependency.</param>
        /// <param name="statStudentStatistics">Special stat student statistics action.</param>
        public static void RegisterAllProcessors(
            ReportProcessorFactory factory,
            IUniversityQueryService university = null,
            IEduSystemQueryService eduSystem = null,
            IPeriodQueryService period = null,
            Agent_Conn agentConnection = null,
            ISysSequenceService sysSequence = null,
            Func<IUnitOfWork> unitOfWorkFactory = null,
            InputDataAction<STAT_STUDENT_STATISTICS> statStudentStatistics = null)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            // Register processors that only need DynamicArgList
            RegisterSimpleProcessors(factory);

            // Register processors that require dependencies
            if (university != null && eduSystem != null && period != null && agentConnection != null)
            {
                RegisterProcessorsWithDependencies(factory, university, eduSystem, period, agentConnection, sysSequence, unitOfWorkFactory, statStudentStatistics);
            }
        }

        /// <summary>
        /// Registers processors that only require DynamicArgList (no additional dependencies).
        /// </summary>
        private static void RegisterSimpleProcessors(ReportProcessorFactory factory)
        {
            // Batch 1: Original POC processors (1-10)
            factory.Register<MoeTuitionFeeStandardProcessor>("MOE_TUITION_FEE_STANDARD");
            factory.Register<TuitionAndMiscellaneousFeesExemptionProcessor>("TuitionAndMiscellaneousFeesExemption");
            factory.Register<SirdInternationalUniversityCooperationProcessor>("SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION");
            factory.Register<SirdAccommodationStatusProcessor>("SIRD_ACCOMMODATION_STATUS");
            factory.Register<SirdAssistancesForStudentProcessor>("SIRD_ASSISTANCES_FOR_STUDENT");
            factory.Register<SirdTeacherStatisticsProcessor>("SIRD_TEACHER_STATISTICS");
            factory.Register<SirdContinuingEducationAndExchangeStudentsStatisticsProcessor>("SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS");

            // Batch 2: Processors 11-30
            factory.Register<MemberOfTheBoardRelativeByBloodProcessor>("MemberOfTheBoardRelativeByBlood");
            factory.Register<SirdIndustryCooperativeResearchProjectProcessor>("SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT");
            factory.Register<SirdResearchAuthorizationProcessor>("SIRD_RESEARCH_AUTHORIZATION_STATISTICS");
            factory.Register<SirdIntellectualPropertyProcessor>("SIRD_INTELLECTUAL_PROPERTY_STATISTICS");
            factory.Register<SirdTeacherResearchSponsorProcessor>("SIRD_TEACHER_RESEARCH_SPONSOR");
            factory.Register<SirdCompulsoryCourseCreditsProcessor>("SIRD_COMPULSORY_COURSE_CREDITS");
            factory.Register<SirdGraduateCreditStructureProcessor>("SIRD_GRADUATE_CREDIT_STRUCTURE");
            factory.Register<SirdFreshmanSourceProcessor>("SirdFreshmanSourceStatistics");
            factory.Register<UniversityUserUpdateProcessor>("UniversityUserUpdate");
            factory.Register<UniversityContactNotificationProcessor>("UniversityContactNotification");
            factory.Register<StudbFllowUpOfStudentStatusProcessor>("StudbFllowUpOfStudentStatus");
            factory.Register<StudbFllowUpOfDropOutStudentProcessor>("StudbFllowUpOfDropOutStudent");
            factory.Register<RegularTeacherReducingTeachingHoursProcessor>("RegularTeacherReducingTeachingHours");
            factory.Register<SirdParticipationProcessor>("SirdParticipationStatisticscs");
            factory.Register<SirdUniversityOutsideTeachingStaffPayAndRateProcessor>("SirdUniversityOutsideTeachingStaffPayAndRate");
            factory.Register<SirdUniversityOutsideTechnicianPayAndRateProcessor>("SirdUniversityOutsideTechnicianPayAndRate");
            factory.Register<StatUniversityTeacherTypeProcessor>("StatUniversityTeacherType");
            factory.Register<SirdUniversityOutsideTeacherAndRateProcessor>("SirdUniversityOutsideTeacherAndRate");
            factory.Register<SirdUniversityUnqualifiedAcadDirectorProcessor>("SirdUniversityUnqualifiedAcadDirector");
            RegisterConvertedSimpleProcessors(factory);
        }

        /// <summary>
        /// Registers processors that require dependencies (university, eduSystem, period, agentConnection, sysSequence, statStudentStatistics).
        /// </summary>
        private static void RegisterProcessorsWithDependencies(
            ReportProcessorFactory factory,
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agentConnection,
            ISysSequenceService sysSequence,
            Func<IUnitOfWork> unitOfWorkFactory,
            InputDataAction<STAT_STUDENT_STATISTICS> statStudentStatistics)
        {
            // Batch 1: Original POC processors with dependencies
            // Processors with full dependencies (university, eduSystem, period, agentConnection)
            factory.Register("SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS", () =>
                new SirdJointDualDegreeStudentsStatisticsProcessor(university, eduSystem, period, agentConnection));

            factory.Register("SIRD_STUDY_SITUATION_STATISTICS", () =>
                new SirdStudySituationStatisticsProcessor(university, eduSystem, period, agentConnection));

            factory.Register("SIRD_DELAY_GRADUATION_STATISTICS", () =>
                new SirdDelayGraduationStatisticsProcessor(university, eduSystem, period, agentConnection));

            // Processors with partial dependencies (university, period, agentConnection)
            factory.Register("SIRD_EMPLOYMENT_COUNSELOR", () =>
                new SirdEmploymentCounselorProcessor(university, period, agentConnection));

            // Batch 2: Processors 11-30 with dependencies
            // Processor with period, university, sysSequence dependencies
            if (sysSequence != null)
            {
                factory.Register("StudbStudentStatistics", () =>
                    new StudbStudentStatisticsProcessor(period, university, sysSequence));
            }

            // Batch 3+: Additional processors with dependencies
            // Processors with university dependency only
            factory.Register("MoeLectureInfo", () =>
                new MoeLectureInfoProcessor(university));

            factory.Register("STAT_FOREIGN_STUDENT_STATISTICS", () =>
                new StatForeignStudentStatisticsProcessor(university));

            factory.Register("STAT_DROP_OUT_STUDENT_STATISTICS", () =>
                new StatDropOutStudentStatisticsProcessor(university));

            factory.Register("STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS", () =>
                new StatUniversityDropOutStudentStatisticsProcessor(university));

            // Processors with university, period, agentConnection dependencies
            factory.Register("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", () =>
                new StatDepartmentRegistrationRateStatisticsProcessor(university, period, agentConnection));

            // Processors with period, university, sysSequence dependencies
            if (sysSequence != null)
            {
                factory.Register("MoeNonRegularTeacherAvgSalary", () =>
                    new MoeNonRegularTeacherAvgSalaryProcessor(period, university, sysSequence));

                factory.Register("SirdSpinOutAndCooperative", () =>
                    new SirdSpinOutAndCooperativeProcessor(period, university, sysSequence));

                factory.Register("ACCOUNTING_BALANCE_OF_PAYMENTS", () =>
                    new AccountingBalanceOfPaymentsProcessor(period, university, sysSequence));

                if (unitOfWorkFactory == null)
                    throw new InvalidOperationException("unitOfWorkFactory is required to register InstituionalEvaluation processor.");

                factory.Register("InstituionalEvaluation", () =>
                    new InstituionalEvaluationProcessor(period, university, sysSequence, unitOfWorkFactory));
            }

            // Special processor with InputDataAction dependency
            if (statStudentStatistics != null)
            {
                factory.Register("STAT_STUDENT_STATISTICS", () =>
                    new StatStudentStatisticsProcessor(statStudentStatistics));
            }
        }

        private static void RegisterConvertedSimpleProcessors(ReportProcessorFactory factory)
        {
            var processorInterface = typeof(IReportProcessor);
            var types = typeof(ReportProcessorConfiguration).Assembly.GetTypes();

            foreach (var type in types)
            {
                if (type.IsAbstract || !processorInterface.IsAssignableFrom(type))
                    continue;

                if (type.Namespace != "ImportExcel.ReportProcessing.Processors")
                    continue;

                if (type.GetConstructor(Type.EmptyTypes) == null)
                    continue;

                var instance = (IReportProcessor)Activator.CreateInstance(type);
                if (instance == null || string.IsNullOrWhiteSpace(instance.ReportType))
                    continue;

                if (factory.IsRegistered(instance.ReportType))
                    continue;

                var processorType = type;
                var reportType = instance.ReportType;
                factory.Register(reportType, () =>
                    (IReportProcessor)Activator.CreateInstance(processorType));
            }
        }

        /// <summary>
        /// Gets the count of processors that should be registered.
        /// Useful for validation and testing.
        /// </summary>
        public static int ExpectedProcessorCount => 114; // ALL processors migrated: 114 total
    }
}
