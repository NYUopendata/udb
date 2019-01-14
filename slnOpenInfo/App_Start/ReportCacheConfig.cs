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
    public class ReportCacheConfig
    {
        private static readonly Log Log = new Log();

        public static void RegisterReportCache(bool cache)
        {
            if (cache)
            {
                string message = "開始預載";
                Log.WriteLogFile(message, HttpContext.Current.Server.MapPath("~/Log"));

                StatStudentService Student = new StatStudentService();
                Student.FilterExecuting(string.Empty);
                StatUniversityStudentService UniversityStudent = new StatUniversityStudentService();
                UniversityStudent.FilterExecuting(string.Empty);
                StatGraduateStudentService GraduateStudent = new StatGraduateStudentService();
                GraduateStudent.FilterExecuting(string.Empty);
                StatUniversityGraduateStudentService UniversityGraduateStudent = new StatUniversityGraduateStudentService();
                UniversityGraduateStudent.FilterExecuting(string.Empty);

                StatForeignStudentService ForeignStudent = new StatForeignStudentService();
                ForeignStudent.FilterExecuting(string.Empty);

                StatStudentForeignService StudentForeign = new StatStudentForeignService();
                StudentForeign.FilterExecuting(string.Empty);
                StatStudentOverseasHKService StudentOverseasHK = new StatStudentOverseasHKService();
                StudentOverseasHK.FilterExecuting(string.Empty);
                StatStudentChinaService StudentChina = new StatStudentChinaService();
                StudentChina.FilterExecuting(string.Empty);

                StatForeignGraduateStudentService ForeignGraduateStudent = new StatForeignGraduateStudentService();
                ForeignGraduateStudent.FilterExecuting(string.Empty);
                StatUniversityForeignGraduateStudentService UniversityForeignGraduateStudent = new StatUniversityForeignGraduateStudentService();
                UniversityForeignGraduateStudent.FilterExecuting(string.Empty);

                SirdProlongedStudyStudentService ProlongedStudyStudent = new SirdProlongedStudyStudentService();
                ProlongedStudyStudent.FilterExecuting(string.Empty);
                SirdContinuingEducationAndExchangeStudentService ContinuingEducationAndExchangeStudent = new SirdContinuingEducationAndExchangeStudentService();
                ContinuingEducationAndExchangeStudent.FilterExecuting(string.Empty);

                SirdStudySituationInterscholasticService StudySituationInterscholastic = new SirdStudySituationInterscholasticService();
                StudySituationInterscholastic.FilterExecuting(string.Empty);
                SirdStudySituationMinorService StudySituationMinor = new SirdStudySituationMinorService();
                StudySituationMinor.FilterExecuting(string.Empty);
                SirdStudySituationDoubleMajorService StudySituationDoubleMajor = new SirdStudySituationDoubleMajorService();
                StudySituationDoubleMajor.FilterExecuting(string.Empty);

                SirdJointDualDegreeCaseService JointDualDegreeCase = new SirdJointDualDegreeCaseService();
                JointDualDegreeCase.FilterExecuting(string.Empty);
                SirdJointDualDegreeStudentService JointDualDegreeStudent = new SirdJointDualDegreeStudentService();
                JointDualDegreeStudent.FilterExecuting(string.Empty);
                SirdJointDualTransnationalDegreeService JointDualTransnationalDegree = new SirdJointDualTransnationalDegreeService();
                JointDualTransnationalDegree.FilterExecuting(string.Empty);

                StatUniversityRegistrationRateService UniversityRegistrationRate = new StatUniversityRegistrationRateService();
                UniversityRegistrationRate.FilterExecuting(string.Empty);
                StatDepartmentRegistrationRateService DepartmentRegistrationRate = new StatDepartmentRegistrationRateService();
                DepartmentRegistrationRate.FilterExecuting(string.Empty);
                StatSystemRegistrationRateService SystemRegistrationRate = new StatSystemRegistrationRateService();
                SystemRegistrationRate.FilterExecuting(string.Empty);

                StatSuspendStudentService SuspendStudent = new StatSuspendStudentService();
                SuspendStudent.FilterExecuting(string.Empty);
                StatUniversitySuspendStudentService UniversitySuspendStudent = new StatUniversitySuspendStudentService();
                SuspendStudent.FilterExecuting(string.Empty);
                StatDropOutStudentService DropOutStudent = new StatDropOutStudentService();
                DropOutStudent.FilterExecuting(string.Empty);
                StatUniversityDropOutStudentService UniversityDropOutStudent = new StatUniversityDropOutStudentService();
                UniversityDropOutStudent.FilterExecuting(string.Empty);

                SirdUniversityParticipationService UniversityParticipation = new SirdUniversityParticipationService();
                UniversityParticipation.FilterExecuting(string.Empty);
                StudbUniversityStudentSchoolAttendanceRateService UniversityStudentSchoolAttendanceRate = new StudbUniversityStudentSchoolAttendanceRateService();
                UniversityStudentSchoolAttendanceRate.FilterExecuting(string.Empty);

                StatRegularTeacherService RegularTeacher = new StatRegularTeacherService();
                RegularTeacher.FilterExecuting(string.Empty);
                StatUniversityRegularTeacherService UniversityRegularTeacher = new StatUniversityRegularTeacherService();
                UniversityRegularTeacher.FilterExecuting(string.Empty);

                StatPartTimeTeacherService PartTimeTeacher = new StatPartTimeTeacherService();
                PartTimeTeacher.FilterExecuting(string.Empty);
                StatUniversityPartTimeTeacherService UniversityPartTimeTeacher = new StatUniversityPartTimeTeacherService();
                UniversityPartTimeTeacher.FilterExecuting(string.Empty);

                StatForeignTeacherService ForeignTeacher = new StatForeignTeacherService();
                ForeignTeacher.FilterExecuting(string.Empty);
                StatForeignTeacherUniversityService UniversityForeignTeacher = new StatForeignTeacherUniversityService();
                UniversityForeignTeacher.FilterExecuting(string.Empty);

                SirdRegularTeacherClassHourService RegularTeacherClassHour = new SirdRegularTeacherClassHourService();
                RegularTeacherClassHour.FilterExecuting(string.Empty);
                SirdUniversiytRegularTeacherClassHourService UniversiytRegularTeacherClassHour = new SirdUniversiytRegularTeacherClassHourService();
                UniversiytRegularTeacherClassHour.FilterExecuting(string.Empty);

                StatUniversityTeacherStudentRatioService UniversityTeacherStudentRatio = new StatUniversityTeacherStudentRatioService();
                UniversityTeacherStudentRatio.FilterExecuting(string.Empty);
                StatUniversityRegularTeacherYearRatioService UniversityRegularTeacherYearRatio = new StatUniversityRegularTeacherYearRatioService();
                UniversityRegularTeacherYearRatio.FilterExecuting(string.Empty);
                SirdUniversityFullTeacherLvUpAndRateService UniversityFullTeacherLvUpAndRate = new SirdUniversityFullTeacherLvUpAndRateService();
                UniversityFullTeacherLvUpAndRate.FilterExecuting(string.Empty);
                SirdEmplotmentCounselorService EmplotmentCounselor = new SirdEmplotmentCounselorService();
                EmplotmentCounselor.FilterExecuting(string.Empty);

                MoePrivateUniversityInsideRegularTeacherPayAndRateService PrivateUniversityInsideRegularTeacherPayAndRate = new MoePrivateUniversityInsideRegularTeacherPayAndRateService();
                PrivateUniversityInsideRegularTeacherPayAndRate.FilterExecuting(string.Empty);
                MoeUniversityOutsideRegularTeacherPayAndRateService UniversityOutsideRegularTeacherPayAndRate = new MoeUniversityOutsideRegularTeacherPayAndRateService();
                UniversityOutsideRegularTeacherPayAndRate.FilterExecuting(string.Empty);

                SirdUniversityOutsideTeacherAndRateService UniversityOutsideTeacherAndRate = new SirdUniversityOutsideTeacherAndRateService();
                UniversityOutsideTeacherAndRate.FilterExecuting(string.Empty);
                SirdUniversityUnqualifiedAcadDirectorService UniversityUnqualifiedAcadDirector = new SirdUniversityUnqualifiedAcadDirectorService();
                UniversityUnqualifiedAcadDirector.FilterExecuting(string.Empty);

                SirdIndustryCooperativeResearchProjectRatioService IndustryCooperativeResearchProjectRatio = new SirdIndustryCooperativeResearchProjectRatioService();
                IndustryCooperativeResearchProjectRatio.FilterExecuting(string.Empty);
                SirdIndustryCooperativeResearchProjectService IndustryCooperativeResearchProject = new SirdIndustryCooperativeResearchProjectService();
                IndustryCooperativeResearchProject.FilterExecuting(string.Empty);
                SirdPatentAndAuthorizedCountRatioService PatentAndAuthorizedCountRatio = new SirdPatentAndAuthorizedCountRatioService();
                PatentAndAuthorizedCountRatio.FilterExecuting(string.Empty);
                SirdIntellectualPropertyUseService IntellectualPropertyUse = new SirdIntellectualPropertyUseService();
                IntellectualPropertyUse.FilterExecuting(string.Empty);
                SirdRegularTeacherSurveyProjectFundsService RegularTeacherSurveyProjectFunds = new SirdRegularTeacherSurveyProjectFundsService();
                RegularTeacherSurveyProjectFunds.FilterExecuting(string.Empty);

                SirdSchoolFeesChargesStandardsService SchoolFeesChargesStandards = new SirdSchoolFeesChargesStandardsService();
                SchoolFeesChargesStandards.FilterExecuting(string.Empty);
                SirdTuitionTollCollegeService TuitionTollCollege = new SirdTuitionTollCollegeService();
                TuitionTollCollege.FilterExecuting(string.Empty);
                SirdRequiredElectiveSubjectEarnService RequiredElectiveSubjectEarn = new SirdRequiredElectiveSubjectEarnService();
                RequiredElectiveSubjectEarn.FilterExecuting(string.Empty);
                SirdGraduateEarnService GraduateEarn = new SirdGraduateEarnService();
                GraduateEarn.FilterExecuting(string.Empty);
                SirdCoursesAndRatioService CoursesAndRatio = new SirdCoursesAndRatioService();
                CoursesAndRatio.FilterExecuting(string.Empty);
                StatLibaryService StatLibary = new StatLibaryService();
                StatLibary.FilterExecuting(string.Empty);
                StatLibaryBookInforMationFundingService LibaryBookInforMationFunding = new StatLibaryBookInforMationFundingService();
                LibaryBookInforMationFunding.FilterExecuting(string.Empty);

                StatSchoolBuildingsAndAreaService SchoolBuildingsAndArea = new StatSchoolBuildingsAndAreaService();
                SchoolBuildingsAndArea.FilterExecuting(string.Empty);
                StatStudentDormitoryService StudentDormitory = new StatStudentDormitoryService();
                StudentDormitory.FilterExecuting(string.Empty);
                StatAccommodationStatusService AccommodationStatus = new StatAccommodationStatusService();
                AccommodationStatus.FilterExecuting(string.Empty);
                SirdAssistancesForStudentService AssistancesForStudent = new SirdAssistancesForStudentService();
                AssistancesForStudent.FilterExecuting(string.Empty);
                SirdAssistancesForStudentResourceService AssistancesForStudentResource = new SirdAssistancesForStudentResourceService();
                AssistancesForStudentResource.FilterExecuting(string.Empty);
                MoeTuitionsFeesWavierService TuitionsFeesWavier = new MoeTuitionsFeesWavierService();
                TuitionsFeesWavier.FilterExecuting(string.Empty);
                SirdDirectorAndSupervisorListService DirectorAndSupervisorList = new SirdDirectorAndSupervisorListService();
                DirectorAndSupervisorList.FilterExecuting(string.Empty);
                SirdIRWebsiteListService IRWebsiteList = new SirdIRWebsiteListService();
                IRWebsiteList.FilterExecuting(string.Empty);

                AccountingCashFlowsStatementService CashFlowsStatement = new AccountingCashFlowsStatementService();
                CashFlowsStatement.FilterExecuting(string.Empty);
                AccountingTuitionsFeesIncomeService TuitionsFeesIncome = new AccountingTuitionsFeesIncomeService();
                TuitionsFeesIncome.FilterExecuting(string.Empty);
                AccountingBalanceSheetService BalanceSheet = new AccountingBalanceSheetService();
                BalanceSheet.FilterExecuting(string.Empty);
                AccountingFinanceUrlService FinanceUrl = new AccountingFinanceUrlService();
                FinanceUrl.FilterExecuting(string.Empty);
                AccountingPublicFinanceRatioService PublicFinanceRatio = new AccountingPublicFinanceRatioService();
                PublicFinanceRatio.FilterExecuting(string.Empty);
                AccountingPublicFinancialStatusFollowUpService PublicFinancialStatusFollowUp = new AccountingPublicFinancialStatusFollowUpService();
                PublicFinancialStatusFollowUp.FilterExecuting(string.Empty);

                AccountingPrivateCashFlowsStatementService PrivateCashFlowsStatement = new AccountingPrivateCashFlowsStatementService();
                PrivateCashFlowsStatement.FilterExecuting(string.Empty);
                AccountingPrivateTuitionsFeesIncomeService PrivateTuitionsFeesIncome = new AccountingPrivateTuitionsFeesIncomeService();
                PrivateTuitionsFeesIncome.FilterExecuting(string.Empty);
                AccountingPrivateBalanceSheetService PrivateBalanceSheet = new AccountingPrivateBalanceSheetService();
                PrivateBalanceSheet.FilterExecuting(string.Empty);
                AccountingPrivateFinanceUrlService PrivateFinanceUrl = new AccountingPrivateFinanceUrlService();
                PrivateFinanceUrl.FilterExecuting(string.Empty);
                AccountingPrivateFinanceRatioService PrivateFinanceRatio = new AccountingPrivateFinanceRatioService();
                PrivateFinanceRatio.FilterExecuting(string.Empty);
                AccountingPrivateIncomeService PrivateIncome = new AccountingPrivateIncomeService();
                PrivateIncome.FilterExecuting(string.Empty);
                AccountingPrivateCurrentExpenditureService PrivateCurrentExpenditure = new AccountingPrivateCurrentExpenditureService();
                PrivateCurrentExpenditure.FilterExecuting(string.Empty);
                AccountingPrivateCapitalExpendituresService PrivateCapitalExpenditures = new AccountingPrivateCapitalExpendituresService();
                PrivateCapitalExpenditures.FilterExecuting(string.Empty);
                AccountingPrivateFinancialStatusFollowUpService PrivateFinancialStatusFollowUp = new AccountingPrivateFinancialStatusFollowUpService();
                PrivateFinancialStatusFollowUp.FilterExecuting(string.Empty);
                AccountingPrivateBalanceOfPaymentsService PrivateBalanceOfPayments = new AccountingPrivateBalanceOfPaymentsService();
                PrivateFinancialStatusFollowUp.FilterExecuting(string.Empty);

                message = "預載結束";
                Log.WriteLogFile(message, HttpContext.Current.Server.MapPath("~/Log"));
            }
        }
    }
}