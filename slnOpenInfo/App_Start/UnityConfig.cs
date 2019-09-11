using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using OpenData.Areas.Backend.Controllers.Account;
using OpenData.Controllers.Report.Finance;
using OpenData.Models;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using Unity;
using Unity.Injection;
using Unity.Lifetime;
using Unity.Mvc5;

namespace OpenData
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();
            // register all your components with the container here
            // it is NOT necessary to register your controllers

            // e.g. container.RegisterType<ITestService, TestService>();

            //container.RegisterType<IUserStore<HeipUser>, HeipUserStore>();
            container.RegisterType<DbContext, ApplicationDbContext>(new HierarchicalLifetimeManager());
            container.RegisterType<HeipSignInManager>();
            container.RegisterType<HeipUserManager>();
            //container.RegisterType<UserManager<HeipUser>>(new HierarchicalLifetimeManager());
            //container.RegisterType<IUserStore<HeipUser>, UserStore<HeipUser>>(new HierarchicalLifetimeManager());
            //container.RegisterType<HeipSignInManager>();
            //container.RegisterType<HeipUserManager>();
            //container.RegisterType<IAuthenticationManager>(new InjectionFactory(o => HttpContext.Current.GetOwinContext().Authentication));
            container.RegisterFactory<IAuthenticationManager>(x => HttpContext.Current.GetOwinContext().Authentication);
            container.RegisterType<IUserStore<HeipUser>, UserStore<HeipUser>>(new InjectionConstructor(typeof(ApplicationDbContext)));
            //container.RegisterType<AccountController>(new InjectionConstructor());

            //container.RegisterFactory<IAuthenticationManager,HttpContext.Current.GetOwinContext().Authentication>();
            //        container.RegisterType<IAuthenticationManager>(
            //new InjectionFactory(c => ));

            container.RegisterType<ISysNoticeService, SysNoticeService>();
            container.RegisterType<IUniversityMtlService, UniversityMtlService>();
            container.RegisterSingleton<IStatIscedService, StatIscedService>();
            container.RegisterSingleton<IAreaSchoolService, AreaSchoolService>();
            container.RegisterSingleton<IEduSystemService, EduSystemService>();
            container.RegisterSingleton<IUniversitybyEduSystemService, UniversitybyEduSystemService>();
            container.RegisterType<IStatUniversityRegistrationRateService, StatUniversityRegistrationRateService>();
            container.RegisterSingleton<IUniversitybyISCEDService, UniversitybyISCEDService>();
            container.RegisterType<IReportOperatorService, ReportOperatorService>(TypeLifetime.Scoped);
            container.RegisterType<IReportDisplayService, ReportDisplayService>(TypeLifetime.Scoped);

            #region 學生類

            //        container.RegisterType(
            //AllClasses
            //.FromLoadedAssemblies()
            //.Where(t =>
            //    t.GetInterfaces().Any(i =>
            //        i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>))),
            //WithMappings.FromAllInterfaces);
            container.RegisterType(typeof(IReadOnlyReportService<>), typeof(ReadOnlyReportService<>), TypeLifetime.Scoped);

            container.RegisterType<IStatStudent, StatStudent>(TypeLifetime.Scoped);
            container.RegisterType<IStatStudentService, StatStudentService>(TypeLifetime.Scoped);

            container.RegisterType<IStatUniversityStudentService, StatUniversityStudentService>();
            container.RegisterType<IStatGraduateStudentService, StatGraduateStudentService>();
            container.RegisterType<IStatUniversityGraduateStudentService, StatUniversityGraduateStudentService>();
            container.RegisterType<IStatStudentForeignService, StatStudentForeignService>();
            container.RegisterType<IStatForeignStudentService, StatForeignStudentService>();
            container.RegisterType<IStatStudentOverseasHKService, StatStudentOverseasHKService>();
            container.RegisterType<IStatStudentChinaService, StatStudentChinaService>();
            container.RegisterType<IStatForeignGraduateStudentService, StatForeignGraduateStudentService>();
            container.RegisterType<IStatUniversityForeignGraduateStudentService, StatUniversityForeignGraduateStudentService>();
            container.RegisterType<ISirdProlongedStudyStudentService, SirdProlongedStudyStudentService>();
            container.RegisterType<ISirdContinuingEducationAndExchangeStudentService, SirdContinuingEducationAndExchangeStudentService>();
            container.RegisterType<ISirdStudySituationInterscholasticService, SirdStudySituationInterscholasticService>();
            container.RegisterType<ISirdStudySituationMinorService, SirdStudySituationMinorService>();
            container.RegisterType<ISirdStudySituationDoubleMajorService, SirdStudySituationDoubleMajorService>();
            container.RegisterType<ISirdJointDualDegreeCaseService, SirdJointDualDegreeCaseService>();
            container.RegisterType<ISirdJointDualDegreeStudentService, SirdJointDualDegreeStudentService>();
            container.RegisterType<ISirdJointDualTransnationalDegreeService, SirdJointDualTransnationalDegreeService>();
            container.RegisterType<IStatDepartmentRegistrationRateService, StatDepartmentRegistrationRateService>();
            container.RegisterType<IStatSystemRegistrationRateService, StatSystemRegistrationRateService>();
            container.RegisterType<IStatUniversityRegistrationRateService, StatUniversityRegistrationRateService>();
            container.RegisterType<IStatSuspendStudentService, StatSuspendStudentService>();
            container.RegisterType<IStatUniversitySuspendStudentService, StatUniversitySuspendStudentService>();
            container.RegisterType<IStatDropOutStudentService, StatDropOutStudentService>();
            container.RegisterType<IStatUniversityDropOutStudentService, StatUniversityDropOutStudentService>();
            container.RegisterType<ISirdParticipationService, SirdParticipationService>();
            container.RegisterType<ISirdUniversityParticipationService, SirdUniversityParticipationService>();
            container.RegisterType<IStudbUniversityStudentSchoolAttendanceRateService, StudbUniversityStudentSchoolAttendanceRateService>();

            #endregion 學生類

            #region 教職類

            container.RegisterType<IStatRegularTeacherService, StatRegularTeacherService>();
            container.RegisterType<IStatUniversityRegularTeacherService, StatUniversityRegularTeacherService>();
            container.RegisterType<IStatPartTimeTeacherService, StatPartTimeTeacherService>();
            container.RegisterType<IStatUniversityPartTimeTeacherService, StatUniversityPartTimeTeacherService>();
            container.RegisterType<IStatForeignTeacherService, StatForeignTeacherService>();
            container.RegisterType<IStatForeignTeacherUniversityService, StatForeignTeacherUniversityService>();
            container.RegisterType<ISirdRegularTeacherClassHourService, SirdRegularTeacherClassHourService>();
            container.RegisterType<ISirdUniversityRegularTeacherClassHourService, SirdUniversityRegularTeacherClassHourService>();
            container.RegisterType<IStatUniversityTeacherStudentRatioService, StatUniversityTeacherStudentRatioService>();
            container.RegisterType<IStatUniversityRegularTeacherYearRatioService, StatUniversityRegularTeacherYearRatioService>();
            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRateService, SirdUniversityFullTeacherLvUpAndRateService>();
            container.RegisterType<ISirdEmplotmentCounselorService, SirdEmplotmentCounselorService>();
            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRateService, MoePrivateUniversityInsideRegularTeacherPayAndRateService>();
            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRateService, MoeUniversityOutsideRegularTeacherPayAndRateService>();
            container.RegisterType<ISirdUniversityOutsideTeacherAndRateService, SirdUniversityOutsideTeacherAndRateService>();
            container.RegisterType<ISirdUniversityUnqualifiedAcadDirectorService, SirdUniversityUnqualifiedAcadDirectorService>();
            container.RegisterType<ISirdRegularResearchersService, SirdRegularResearchersService>();
            container.RegisterType<ISirdUniversityRegularResearchersService, SirdUniversityRegularResearchersService>();

            #endregion 教職類

            #region 研究類

            container.RegisterType<ISirdIndustryCooperativeResearchProjectRatioService, SirdIndustryCooperativeResearchProjectRatioService>();
            container.RegisterType<ISirdIndustryCooperativeResearchProjectService, SirdIndustryCooperativeResearchProjectService>();
            container.RegisterType<ISirdPatentAndAuthorizedCountRatioService, SirdPatentAndAuthorizedCountRatioService>();
            container.RegisterType<ISirdIntellectualPropertyUseService, SirdIntellectualPropertyUseService>();
            container.RegisterType<ISirdRegularTeacherSurveyProjectFundsService, SirdRegularTeacherSurveyProjectFundsService>();

            #endregion 研究類

            #region 校務類

            container.RegisterType<ISirdSchoolFeesChargesStandardsService, SirdSchoolFeesChargesStandardsService>();
            container.RegisterType<ISirdTuitionTollCollegeService, SirdTuitionTollCollegeService>();
            container.RegisterType<ISirdRequiredElectiveSubjectEarnService, SirdRequiredElectiveSubjectEarnService>();
            container.RegisterType<ISirdGraduateEarnService, SirdGraduateEarnService>();
            container.RegisterType<ISirdCoursesAndRatioService, SirdCoursesAndRatioService>();
            container.RegisterType<IStatLibaryService, StatLibaryService>();
            container.RegisterType<IStatLibaryBookInforMationFundingService, StatLibaryBookInforMationFundingService>();
            container.RegisterType<IStatSchoolBuildingsAndAreaService, StatSchoolBuildingsAndAreaService>();
            container.RegisterType<IStatStudentDormitoryService, StatStudentDormitoryService>();
            container.RegisterType<IStatAccommodationStatusService, StatAccommodationStatusService>();
            container.RegisterType<ISirdAssistancesForStudentService, SirdAssistancesForStudentService>();
            container.RegisterType<ISirdAssistancesForStudentResourceService, SirdAssistancesForStudentResourceService>();
            container.RegisterType<IMoeTuitionsFeesWavierService, MoeTuitionsFeesWavierService>();
            container.RegisterType<ISirdDirectorAndSupervisorListService, SirdDirectorAndSupervisorListService>();
            container.RegisterType<ISirdIRWebsiteListService, SirdIRWebsiteListService>();

            #endregion 校務類

            #region 國立財務

            container.RegisterType<IAccountingCashFlowsStatementService, AccountingCashFlowsStatementService>();
            container.RegisterType<IAccountingTuitionsFeesIncomeService, AccountingTuitionsFeesIncomeService>();
            container.RegisterType<IAccountingBalanceSheetService, AccountingBalanceSheetService>();
            container.RegisterType<IAccountingFinanceUrlService, AccountingFinanceUrlService>();
            container.RegisterType<IAccountingPublicFinanceRatioService, AccountingPublicFinanceRatioService>();
            container.RegisterType<IAccountingPublicFinancialStatusFollowUpService, AccountingPublicFinancialStatusFollowUpService>();

            #endregion 國立財務

            #region 私立財務

            container.RegisterType<IAccountingPrivateCashFlowsStatementService, AccountingPrivateCashFlowsStatementService>();
            //container.RegisterType<AccountingPrivateCashFlowsStatementController>(new InjectionConstructor(container.Resolve<IAccountingCashFlowsStatementService>("PrivateCashFlowsStatement")));

            container.RegisterType<IAccountingPrivateBalanceSheetService, AccountingPrivateBalanceSheetService>();
            //container.RegisterType<AccountingPrivateBalanceSheetController>(new InjectionConstructor(container.Resolve<IAccountingBalanceSheetService>("PrivateBalanceOfPayments")));

            container.RegisterType<IAccountingPrivateTuitionsFeesIncomeService, AccountingPrivateTuitionsFeesIncomeService>();
            //container.RegisterType<AccountingPrivateTuitionsFeesIncomeController>(new InjectionConstructor(container.Resolve<IAccountingTuitionsFeesIncomeService>("PrivateTuitionsFeesIncome")));

            container.RegisterType<IAccountingPrivateFinanceUrlService, AccountingPrivateFinanceUrlService>();
            //container.RegisterType<AccountingPrivateFinanceUrlController>(new InjectionConstructor(container.Resolve<IAccountingFinanceUrlService>("PrivateFinanceUrl")));

            container.RegisterType<IAccountingPrivateFinanceRatioService, AccountingPrivateFinanceRatioService>();

            container.RegisterType<IAccountingPrivateIncomeService, AccountingPrivateIncomeService>();

            container.RegisterType<IAccountingPrivateCurrentExpenditureService, AccountingPrivateCurrentExpenditureService>();

            container.RegisterType<IAccountingPrivateCapitalExpendituresService, AccountingPrivateCapitalExpendituresService>();

            container.RegisterType<IAccountingPrivateFinancialStatusFollowUpService, AccountingPrivateFinancialStatusFollowUpService>();

            container.RegisterType<IAccountingPrivateBalanceOfPaymentsService, AccountingPrivateBalanceOfPaymentsService>();

            container.RegisterType<IAccountingPrivateFinanceRatioAndMonitoringIndicatorService, AccountingPrivateFinanceRatioAndMonitoringIndicatorService>();

            #endregion 私立財務

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}