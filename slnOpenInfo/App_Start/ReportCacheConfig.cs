using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer;
using OpenData.Helpers.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.App_Start
{
    public sealed  class ReportCacheConfig
    {
        private static readonly Log Log = new Log();

        public static void RegisterReportCache(bool cache)
        {
            //if (cache)
            //{
            //    string message = "開始預載";
            //    Log.WriteLogFile(message, HttpContext.Current.Server.MapPath("~/Log"));

            //    //StatStudentService Student = new StatStudentService();
            //    //Student.FilterExecuting(string.Empty, false);
            //    StatUniversityStudentService UniversityStudent = new StatUniversityStudentService();
            //    UniversityStudent.FilterExecuting(string.Empty, false);
            //    StatGraduateStudentService GraduateStudent = new StatGraduateStudentService();
            //    GraduateStudent.FilterExecuting(string.Empty, false);
            //    StatUniversityGraduateStudentService UniversityGraduateStudent = new StatUniversityGraduateStudentService();
            //    UniversityGraduateStudent.FilterExecuting(string.Empty, false);

            //    StatOutlandStudentService ForeignStudent = new StatOutlandStudentService();
            //    ForeignStudent.FilterExecuting(string.Empty, false);

            //    StatForeignStudentService StudentForeign = new StatForeignStudentService();
            //    StudentForeign.FilterExecuting(string.Empty, false);
            //    StatStudentOverseasHKService StudentOverseasHK = new StatStudentOverseasHKService();
            //    StudentOverseasHK.FilterExecuting(string.Empty, false);
            //    StatStudentChinaService StudentChina = new StatStudentChinaService();
            //    StudentChina.FilterExecuting(string.Empty, false);

            //    StatForeignGraduateStudentService ForeignGraduateStudent = new StatForeignGraduateStudentService();
            //    ForeignGraduateStudent.FilterExecuting(string.Empty, false);
            //    StatUniversityForeignGraduateStudentService UniversityForeignGraduateStudent = new StatUniversityForeignGraduateStudentService();
            //    UniversityForeignGraduateStudent.FilterExecuting(string.Empty, false);

            //    SirdProlongedStudyStudentService ProlongedStudyStudent = new SirdProlongedStudyStudentService();
            //    ProlongedStudyStudent.FilterExecuting(string.Empty, false);
            //    SirdContinuingEducationAndExchangeStudentService ContinuingEducationAndExchangeStudent = new SirdContinuingEducationAndExchangeStudentService();
            //    ContinuingEducationAndExchangeStudent.FilterExecuting(string.Empty, false);

            //    SirdStudySituationInterscholasticService StudySituationInterscholastic = new SirdStudySituationInterscholasticService();
            //    StudySituationInterscholastic.FilterExecuting(string.Empty, false);
            //    SirdStudySituationMinorService StudySituationMinor = new SirdStudySituationMinorService();
            //    StudySituationMinor.FilterExecuting(string.Empty, false);
            //    SirdStudySituationDoubleMajorService StudySituationDoubleMajor = new SirdStudySituationDoubleMajorService();
            //    StudySituationDoubleMajor.FilterExecuting(string.Empty, false);

            //    SirdJointDualDegreeCaseService JointDualDegreeCase = new SirdJointDualDegreeCaseService();
            //    JointDualDegreeCase.FilterExecuting(string.Empty, false);
            //    SirdJointDualDegreeStudentService JointDualDegreeStudent = new SirdJointDualDegreeStudentService();
            //    JointDualDegreeStudent.FilterExecuting(string.Empty, false);
            //    SirdJointDualTransnationalDegreeService JointDualTransnationalDegree = new SirdJointDualTransnationalDegreeService();
            //    JointDualTransnationalDegree.FilterExecuting(string.Empty, false);

            //    StatUniversityRegistrationRateService UniversityRegistrationRate = new StatUniversityRegistrationRateService();
            //    UniversityRegistrationRate.FilterExecuting(string.Empty, false);
            //    StatDepartmentRegistrationRateService DepartmentRegistrationRate = new StatDepartmentRegistrationRateService();
            //    DepartmentRegistrationRate.FilterExecuting(string.Empty, false);
            //    StatSystemRegistrationRateService SystemRegistrationRate = new StatSystemRegistrationRateService();
            //    SystemRegistrationRate.FilterExecuting(string.Empty, false);

            //    StatSuspendStudentService SuspendStudent = new StatSuspendStudentService();
            //    SuspendStudent.FilterExecuting(string.Empty, false);
            //    StatUniversitySuspendStudentService UniversitySuspendStudent = new StatUniversitySuspendStudentService();
            //    SuspendStudent.FilterExecuting(string.Empty, false);
            //    StatDropOutStudentService DropOutStudent = new StatDropOutStudentService();
            //    DropOutStudent.FilterExecuting(string.Empty, false);
            //    StatUniversityDropOutStudentService UniversityDropOutStudent = new StatUniversityDropOutStudentService();
            //    UniversityDropOutStudent.FilterExecuting(string.Empty, false);

            //    SirdUniversityParticipationService UniversityParticipation = new SirdUniversityParticipationService();
            //    UniversityParticipation.FilterExecuting(string.Empty, false);
            //    StudbUniversityStudentSchoolAttendanceRateService UniversityStudentSchoolAttendanceRate = new StudbUniversityStudentSchoolAttendanceRateService();
            //    UniversityStudentSchoolAttendanceRate.FilterExecuting(string.Empty, false);

            //    StatRegularTeacherService RegularTeacher = new StatRegularTeacherService();
            //    RegularTeacher.FilterExecuting(string.Empty, false);
            //    StatUniversityRegularTeacherService UniversityRegularTeacher = new StatUniversityRegularTeacherService();
            //    UniversityRegularTeacher.FilterExecuting(string.Empty, false);

            //    StatPartTimeTeacherService PartTimeTeacher = new StatPartTimeTeacherService();
            //    PartTimeTeacher.FilterExecuting(string.Empty, false);
            //    StatUniversityPartTimeTeacherService UniversityPartTimeTeacher = new StatUniversityPartTimeTeacherService();
            //    UniversityPartTimeTeacher.FilterExecuting(string.Empty, false);

            //    StatForeignTeacherService ForeignTeacher = new StatForeignTeacherService();
            //    ForeignTeacher.FilterExecuting(string.Empty, false);
            //    StatForeignTeacherUniversityService UniversityForeignTeacher = new StatForeignTeacherUniversityService();
            //    UniversityForeignTeacher.FilterExecuting(string.Empty, false);

            //    SirdRegularTeacherClassHourService RegularTeacherClassHour = new SirdRegularTeacherClassHourService();
            //    RegularTeacherClassHour.FilterExecuting(string.Empty, false);
            //    SirdUniversityRegularTeacherClassHourService UniversiytRegularTeacherClassHour = new SirdUniversityRegularTeacherClassHourService();
            //    UniversiytRegularTeacherClassHour.FilterExecuting(string.Empty, false);

            //    StatUniversityTeacherStudentRatioService UniversityTeacherStudentRatio = new StatUniversityTeacherStudentRatioService();
            //    UniversityTeacherStudentRatio.FilterExecuting(string.Empty, false);
            //    StatUniversityRegularTeacherYearRatioService UniversityRegularTeacherYearRatio = new StatUniversityRegularTeacherYearRatioService();
            //    UniversityRegularTeacherYearRatio.FilterExecuting(string.Empty, false);
            //    SirdUniversityFullTeacherLvUpAndRateService UniversityFullTeacherLvUpAndRate = new SirdUniversityFullTeacherLvUpAndRateService();
            //    UniversityFullTeacherLvUpAndRate.FilterExecuting(string.Empty, false);
            //    SirdEmplotmentCounselorService EmplotmentCounselor = new SirdEmplotmentCounselorService();
            //    EmplotmentCounselor.FilterExecuting(string.Empty, false);

            //    MoePrivateUniversityInsideRegularTeacherPayAndRateService PrivateUniversityInsideRegularTeacherPayAndRate = new MoePrivateUniversityInsideRegularTeacherPayAndRateService();
            //    PrivateUniversityInsideRegularTeacherPayAndRate.FilterExecuting(string.Empty, false);
            //    MoeUniversityOutsideRegularTeacherPayAndRateService UniversityOutsideRegularTeacherPayAndRate = new MoeUniversityOutsideRegularTeacherPayAndRateService();
            //    UniversityOutsideRegularTeacherPayAndRate.FilterExecuting(string.Empty, false);

            //    SirdUniversityOutsideTeacherAndRateService UniversityOutsideTeacherAndRate = new SirdUniversityOutsideTeacherAndRateService();
            //    UniversityOutsideTeacherAndRate.FilterExecuting(string.Empty, false);
            //    SirdUniversityUnqualifiedAcadDirectorService UniversityUnqualifiedAcadDirector = new SirdUniversityUnqualifiedAcadDirectorService();
            //    UniversityUnqualifiedAcadDirector.FilterExecuting(string.Empty, false);

            //    SirdIndustryCooperativeResearchProjectRatioService IndustryCooperativeResearchProjectRatio = new SirdIndustryCooperativeResearchProjectRatioService();
            //    IndustryCooperativeResearchProjectRatio.FilterExecuting(string.Empty, false);
            //    SirdIndustryCooperativeResearchProjectService IndustryCooperativeResearchProject = new SirdIndustryCooperativeResearchProjectService();
            //    IndustryCooperativeResearchProject.FilterExecuting(string.Empty, false);
            //    SirdPatentAndAuthorizedCountRatioService PatentAndAuthorizedCountRatio = new SirdPatentAndAuthorizedCountRatioService();
            //    PatentAndAuthorizedCountRatio.FilterExecuting(string.Empty, false);
            //    SirdIntellectualPropertyUseService IntellectualPropertyUse = new SirdIntellectualPropertyUseService();
            //    IntellectualPropertyUse.FilterExecuting(string.Empty, false);
            //    SirdRegularTeacherSurveyProjectFundsService RegularTeacherSurveyProjectFunds = new SirdRegularTeacherSurveyProjectFundsService();
            //    RegularTeacherSurveyProjectFunds.FilterExecuting(string.Empty, false);

            //    SirdSchoolFeesChargesStandardsService SchoolFeesChargesStandards = new SirdSchoolFeesChargesStandardsService();
            //    SchoolFeesChargesStandards.FilterExecuting(string.Empty, false);
            //    SirdTuitionTollCollegeService TuitionTollCollege = new SirdTuitionTollCollegeService();
            //    TuitionTollCollege.FilterExecuting(string.Empty, false);
            //    SirdRequiredElectiveSubjectEarnService RequiredElectiveSubjectEarn = new SirdRequiredElectiveSubjectEarnService();
            //    RequiredElectiveSubjectEarn.FilterExecuting(string.Empty, false);
            //    SirdGraduateEarnService GraduateEarn = new SirdGraduateEarnService();
            //    GraduateEarn.FilterExecuting(string.Empty, false);
            //    SirdCoursesAndRatioService CoursesAndRatio = new SirdCoursesAndRatioService();
            //    CoursesAndRatio.FilterExecuting(string.Empty, false);
            //    StatLibaryService StatLibary = new StatLibaryService();
            //    StatLibary.FilterExecuting(string.Empty, false);
            //    StatLibaryBookInforMationFundingService LibaryBookInforMationFunding = new StatLibaryBookInforMationFundingService();
            //    LibaryBookInforMationFunding.FilterExecuting(string.Empty, false);

            //    StatSchoolBuildingsAndAreaService SchoolBuildingsAndArea = new StatSchoolBuildingsAndAreaService();
            //    SchoolBuildingsAndArea.FilterExecuting(string.Empty, false);
            //    StatStudentDormitoryService StudentDormitory = new StatStudentDormitoryService();
            //    StudentDormitory.FilterExecuting(string.Empty, false);
            //    StatAccommodationStatusService AccommodationStatus = new StatAccommodationStatusService();
            //    AccommodationStatus.FilterExecuting(string.Empty, false);
            //    SirdAssistancesForStudentService AssistancesForStudent = new SirdAssistancesForStudentService();
            //    AssistancesForStudent.FilterExecuting(string.Empty, false);
            //    SirdAssistancesForStudentResourceService AssistancesForStudentResource = new SirdAssistancesForStudentResourceService();
            //    AssistancesForStudentResource.FilterExecuting(string.Empty, false);
            //    MoeTuitionsFeesWavierService TuitionsFeesWavier = new MoeTuitionsFeesWavierService();
            //    TuitionsFeesWavier.FilterExecuting(string.Empty, false);
            //    SirdDirectorAndSupervisorListService DirectorAndSupervisorList = new SirdDirectorAndSupervisorListService();
            //    DirectorAndSupervisorList.FilterExecuting(string.Empty, false);
            //    SirdIRWebsiteListService IRWebsiteList = new SirdIRWebsiteListService();
            //    IRWebsiteList.FilterExecuting(string.Empty, false);

            //    AccountingCashFlowsStatementService CashFlowsStatement = new AccountingCashFlowsStatementService();
            //    CashFlowsStatement.FilterExecuting(string.Empty, false);
            //    AccountingTuitionsFeesIncomeService TuitionsFeesIncome = new AccountingTuitionsFeesIncomeService();
            //    TuitionsFeesIncome.FilterExecuting(string.Empty, false);
            //    AccountingBalanceSheetService BalanceSheet = new AccountingBalanceSheetService();
            //    BalanceSheet.FilterExecuting(string.Empty, false);
            //    AccountingFinanceUrlService FinanceUrl = new AccountingFinanceUrlService();
            //    FinanceUrl.FilterExecuting(string.Empty, false);
            //    AccountingPublicFinanceRatioService PublicFinanceRatio = new AccountingPublicFinanceRatioService();
            //    PublicFinanceRatio.FilterExecuting(string.Empty, false);
            //    AccountingPublicFinancialStatusFollowUpService PublicFinancialStatusFollowUp = new AccountingPublicFinancialStatusFollowUpService();
            //    PublicFinancialStatusFollowUp.FilterExecuting(string.Empty, false);

            //    AccountingPrivateCashFlowsStatementService PrivateCashFlowsStatement = new AccountingPrivateCashFlowsStatementService();
            //    PrivateCashFlowsStatement.FilterExecuting(string.Empty, false);
            //    AccountingPrivateTuitionsFeesIncomeService PrivateTuitionsFeesIncome = new AccountingPrivateTuitionsFeesIncomeService();
            //    PrivateTuitionsFeesIncome.FilterExecuting(string.Empty, false);
            //    AccountingPrivateBalanceSheetService PrivateBalanceSheet = new AccountingPrivateBalanceSheetService();
            //    PrivateBalanceSheet.FilterExecuting(string.Empty, false);
            //    AccountingPrivateFinanceUrlService PrivateFinanceUrl = new AccountingPrivateFinanceUrlService();
            //    PrivateFinanceUrl.FilterExecuting(string.Empty, false);
            //    AccountingPrivateFinanceRatioService PrivateFinanceRatio = new AccountingPrivateFinanceRatioService();
            //    PrivateFinanceRatio.FilterExecuting(string.Empty, false);
            //    AccountingPrivateIncomeService PrivateIncome = new AccountingPrivateIncomeService();
            //    PrivateIncome.FilterExecuting(string.Empty, false);
            //    AccountingPrivateCurrentExpenditureService PrivateCurrentExpenditure = new AccountingPrivateCurrentExpenditureService();
            //    PrivateCurrentExpenditure.FilterExecuting(string.Empty, false);
            //    AccountingPrivateCapitalExpendituresService PrivateCapitalExpenditures = new AccountingPrivateCapitalExpendituresService();
            //    PrivateCapitalExpenditures.FilterExecuting(string.Empty, false);
            //    AccountingPrivateFinancialStatusFollowUpService PrivateFinancialStatusFollowUp = new AccountingPrivateFinancialStatusFollowUpService();
            //    PrivateFinancialStatusFollowUp.FilterExecuting(string.Empty, false);
            //    AccountingPrivateBalanceOfPaymentsService PrivateBalanceOfPayments = new AccountingPrivateBalanceOfPaymentsService();
            //    PrivateFinancialStatusFollowUp.FilterExecuting(string.Empty, false);

            //    message = "預載結束";
            //    Log.WriteLogFile(message, HttpContext.Current.Server.MapPath("~/Log"));
            //}
        }
    }
}