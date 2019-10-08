using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Domain.Teacher.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Service.Report;
using IP_Web.Service.Report.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using OpenData.Models;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using Unity;
using Unity.Lifetime;
using Unity.Mvc5;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.Extension.Password.Interface;
using IP_Web.Extension;
using IP_Web.Extension.Pagination;
using IP_Web.Service.System.ViewModel;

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
            container.RegisterType<DbContext, ApplicationDbContext>(new HierarchicalLifetimeManager());

            container.RegisterFactory<IAuthenticationManager>(x => HttpContext.Current.GetOwinContext().Authentication);
            //container.RegisterType<IUserStore<HeipUser>, UserStore<HeipUser>>(new InjectionConstructor(typeof(ApplicationDbContext)));
            container.RegisterType<IUserStore<HeipUser>, HeipUserStore>();
            container.RegisterType<HeipSignInManager>();
            container.RegisterType<HeipUserManager>();

            container.RegisterSingleton<IStatIscedService, StatIscedService>();
            container.RegisterSingleton<IAreaSchoolService, AreaSchoolService>();
            container.RegisterSingleton<IEduSystemService, EduSystemService>();
            container.RegisterSingleton<IUniversitybyEduSystemService, UniversitybyEduSystemService>();
            container.RegisterType<IStatUniversityRegistrationRateService, StatUniversityRegistrationRateService>();
            container.RegisterSingleton<IUniversitybyISCEDService, UniversitybyISCEDService>();
            container.RegisterType<IReportOperatorService, ReportOperatorService>(TypeLifetime.Scoped);
            container.RegisterType<IReportDisplayService, ReportDisplayService>(TypeLifetime.Scoped);
            container.RegisterType<IPasswordGenerator, PasswordGenerator>(TypeLifetime.Scoped);

            #region ���x

            container.RegisterType<ISysUserService, SysUserService>();
            container.RegisterType<ISysUserGroupService, SysUserGroupService>();
            container.RegisterType<ISysUserGroupFunctionService, SysUserGroupFunctionService>();
            container.RegisterType<ISysUserGroupMatchService, SysUserGroupMatchService>();
            container.RegisterType<ISysFunctionService, SysFunctionService>();

            container.RegisterType<ISysPeriodService, SysPeriodService>();
            container.RegisterType<ISysNoticeService, SysNoticeService>();
            container.RegisterType<ISqcmUniversityService, SqcmUniversityService>();
            container.RegisterType<ISwipEntityService, SwipEntityService>();

            container.RegisterType<ISysStepService, SysStepService>();
            container.RegisterType<ISysStepUserService, SysStepUserService>();
            container.RegisterType<ISysSystemDetailService, SysSystemDetailService>();
            container.RegisterType<IUniversityMtlService, UniversityMtlService>();

            container.RegisterType<ISysComboBoxTypeService, SysComboBoxTypeService>(TypeLifetime.Scoped);
            container.RegisterType<ISysComboBoxListService, SysComboBoxListService>(TypeLifetime.Scoped);
            container.RegisterType<IQcTExpertiseErrorService, QcTExpertiseErrorService>(TypeLifetime.Scoped);
            container.RegisterType<IQcTeacherExpertiseService, QcTeacherExpertiseService>(TypeLifetime.Scoped);

            container.RegisterType<IReportDisplayContactService, ReportDisplayContactService>(TypeLifetime.Scoped);
            container.RegisterType<IReportDisplayService, ReportDisplayService>(TypeLifetime.Scoped);
            container.RegisterType<IReportGroupService, RptGeoupService>(TypeLifetime.Scoped);
            container.RegisterType<IReportImportService, ReportImportService>(TypeLifetime.Scoped);
            container.RegisterType<IReportOperatorService, ReportOperatorService>(TypeLifetime.Scoped);

            container.RegisterType<ISysFileService, SysFileService>(TypeLifetime.Scoped);
            container.RegisterType<IQaOpenDataStatFormAuditService, QaOpenDataStatFormAuditService>(TypeLifetime.Scoped);
            container.RegisterType<IQaOpenDataCurrentStatusService, QaOpenDataCurrentStatusService>(TypeLifetime.Scoped);
            container.RegisterType<IQaOpenDataStatAuditResultService, QaOpenDataStatAuditResultService>(TypeLifetime.Scoped);
            container.RegisterType<IQaOpendataStatAuditSignatureService, QaOpendataStatAuditSignatureService>(TypeLifetime.Scoped);

            container.RegisterType<IAccountingWebService, AccountingWebService>(TypeLifetime.Scoped);
      
            //container.RegisterType(typeof(IService<>), typeof(ServiceBase<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, QaOpenDataCurrentStatus>), TypeLifetime.Scoped);

            #endregion ���x

            #region �ǥ���

            //        container.RegisterType(
            //AllClasses
            //.FromLoadedAssemblies()
            //.Where(t =>
            //    t.GetInterfaces().Any(i =>
            //        i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>))),
            //WithMappings.FromAllInterfaces);

            container.RegisterType(typeof(IReadOnlyAppService<>), typeof(ReadOnlyAppReportService<>), TypeLifetime.Scoped);
            container.RegisterType(typeof(IStatCardAppService<>), typeof(StatCardAppService<>), TypeLifetime.Scoped);
            container.RegisterType(typeof(IReadOnlyReportService<>), typeof(ReadOnlyReportService<>), TypeLifetime.Scoped);

            container.RegisterType<IStatStudent, StatStudent>(TypeLifetime.Scoped);

            container.RegisterType<IStatStudentService, StatStudentService>(TypeLifetime.Scoped);
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentViewModel>), typeof(ReadOnlyAppReportService<StatStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentViewModel>), typeof(StatStudentService));

            container.RegisterType<IStatUniversityStudentService, StatUniversityStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityStudentViewModel>), typeof(StatUniversityStudentService));

            container.RegisterType<IStatGraduateStudentService, StatGraduateStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatGraduateStudentViewModel>), typeof(StatGraduateStudentService));

            container.RegisterType<IStatUniversityGraduateStudentService, StatUniversityGraduateStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityGraduateStudentViewModel>), typeof(StatUniversityGraduateStudentService));

            container.RegisterType<IStatForeignStudentService, StatForeignStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignStudentViewModel>), typeof(ReadOnlyAppReportService<StatForeignStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignStudentViewModel>), typeof(StatForeignStudentService));

            container.RegisterType<IStatOutlandStudentService, StatOutlandStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatOutlandStudentViewModel>), typeof(ReadOnlyAppReportService<StatOutlandStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatOutlandStudentViewModel>), typeof(StatOutlandStudentService));

            container.RegisterType<IStatStudentOverseasHKService, StatStudentOverseasHKService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentOverseasHKViewModel>), typeof(ReadOnlyAppReportService<StatStudentOverseasHKViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentOverseasHKViewModel>), typeof(StatStudentOverseasHKService));

            container.RegisterType<IStatStudentChinaService, StatStudentChinaService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentChinaViewModel>), typeof(ReadOnlyAppReportService<StatStudentChinaViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentChinaViewModel>), typeof(StatStudentChinaService));

            container.RegisterType<IStatForeignGraduateStudentService, StatForeignGraduateStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignGraduateStudentViewModel>), typeof(StatForeignGraduateStudentService));

            container.RegisterType<IStatUniversityForeignGraduateStudentService, StatUniversityForeignGraduateStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityForeignGraduateStudentViewModel>), typeof(StatUniversityForeignGraduateStudentService));

            container.RegisterType<ISirdProlongedStudyStudentService, SirdProlongedStudyStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdProlongedStudyStudentViewModel>), typeof(ReadOnlyAppReportService<SirdProlongedStudyStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdProlongedStudyStudentViewModel>), typeof(SirdProlongedStudyStudentService));

            container.RegisterType<ISirdContinuingEducationAndExchangeStudentService, SirdContinuingEducationAndExchangeStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdContinuingEducationAndExchangeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(SirdContinuingEducationAndExchangeStudentService));

            container.RegisterType<ISirdStudySituationInterscholasticService, SirdStudySituationInterscholasticService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationInterscholasticViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationInterscholasticViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationInterscholasticViewModel>), typeof(SirdStudySituationInterscholasticService));

            container.RegisterType<ISirdStudySituationMinorService, SirdStudySituationMinorService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationMinorViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationMinorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationMinorViewModel>), typeof(SirdStudySituationMinorService));

            container.RegisterType<ISirdStudySituationDoubleMajorService, SirdStudySituationDoubleMajorService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationDoubleMajorViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationDoubleMajorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationDoubleMajorViewModel>), typeof(SirdStudySituationDoubleMajorService));

            container.RegisterType<ISirdJointDualDegreeCaseService, SirdJointDualDegreeCaseService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeCaseViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeCaseViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeCaseViewModel>), typeof(SirdJointDualDegreeCaseService));

            container.RegisterType<ISirdJointDualDegreeStudentService, SirdJointDualDegreeStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeStudentViewModel>), typeof(SirdJointDualDegreeStudentService));

            container.RegisterType<ISirdJointDualTransnationalDegreeService, SirdJointDualTransnationalDegreeService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualTransnationalDegreeViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualTransnationalDegreeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualTransnationalDegreeViewModel>), typeof(SirdJointDualTransnationalDegreeService));

            container.RegisterType<IStatDepartmentRegistrationRateService, StatDepartmentRegistrationRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatDepartmentRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatDepartmentRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatDepartmentRegistrationRateViewModel>), typeof(StatDepartmentRegistrationRateService));

            container.RegisterType<IStatSystemRegistrationRateService, StatSystemRegistrationRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatSystemRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatSystemRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSystemRegistrationRateViewModel>), typeof(StatSystemRegistrationRateService));

            container.RegisterType<IStatUniversityRegistrationRateService, StatUniversityRegistrationRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegistrationRateViewModel>), typeof(StatUniversityRegistrationRateService));

            container.RegisterType<IStatSuspendStudentService, StatSuspendStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatSuspendStudentViewModel>), typeof(ReadOnlyAppReportService<StatSuspendStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSuspendStudentViewModel>), typeof(StatSuspendStudentService));

            container.RegisterType<IStatUniversitySuspendStudentService, StatUniversitySuspendStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversitySuspendStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversitySuspendStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversitySuspendStudentViewModel>), typeof(StatUniversitySuspendStudentService));

            container.RegisterType<IStatDropOutStudentService, StatDropOutStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatDropOutStudentViewModel>), typeof(ReadOnlyAppReportService<StatDropOutStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatDropOutStudentViewModel>), typeof(StatDropOutStudentService));

            container.RegisterType<IStatUniversityDropOutStudentService, StatUniversityDropOutStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityDropOutStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityDropOutStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityDropOutStudentViewModel>), typeof(StatUniversityDropOutStudentService));

            container.RegisterType<ISirdParticipationService, SirdParticipationService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdParticipationViewModel>), typeof(ReadOnlyAppReportService<SirdParticipationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdParticipationViewModel>), typeof(SirdParticipationService));

            container.RegisterType<ISirdUniversityParticipationService, SirdUniversityParticipationService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityParticipationViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityParticipationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityParticipationViewModel>), typeof(SirdUniversityParticipationService));

            container.RegisterType<IStudbUniversityStudentSchoolAttendanceRateService, StudbUniversityStudentSchoolAttendanceRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<StudbUniversityStudentSchoolAttendanceRateViewModel>), typeof(ReadOnlyAppReportService<StudbUniversityStudentSchoolAttendanceRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbUniversityStudentSchoolAttendanceRateViewModel>), typeof(StudbUniversityStudentSchoolAttendanceRateService));

            container.RegisterType<ISirdCollegeGrandPeopleService, SirdCollegeGrandPeopleService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdCollegeGrandPeopleViewModel>), typeof(ReadOnlyAppReportService<SirdCollegeGrandPeopleViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdCollegeGrandPeopleViewModel>), typeof(SirdCollegeGrandPeopleService));

            container.RegisterType<IStudbChineseDegreeSuspensionStatusService, StudbChineseDegreeSuspensionStatusService>();
            container.RegisterType(typeof(IReadOnlyAppService<StudbChineseDegreeSuspensionStatusViewModel>), typeof(ReadOnlyAppReportService<StudbChineseDegreeSuspensionStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbChineseDegreeSuspensionStatusViewModel>), typeof(StudbChineseDegreeSuspensionStatusService));

            container.RegisterType<IStudbChineseDegreeDropOutStatusService, StudbChineseDegreeDropOutStatusService>();
            container.RegisterType(typeof(IReadOnlyAppService<StudbChineseDegreeDropOutStatusViewModel>), typeof(ReadOnlyAppReportService<StudbChineseDegreeDropOutStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbChineseDegreeDropOutStatusViewModel>), typeof(StudbChineseDegreeDropOutStatusService));


            #endregion �ǥ���

            #region ��¾��

            container.RegisterType<IStatRegularTeacherService, StatRegularTeacherService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatRegularTeacherViewModel>), typeof(StatRegularTeacherService));

            container.RegisterType<IStatUniversityRegularTeacherService, StatUniversityRegularTeacherService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherViewModel>), typeof(StatUniversityRegularTeacherService));

            container.RegisterType<IStatPartTimeTeacherService, StatPartTimeTeacherService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatPartTimeTeacherViewModel>), typeof(StatPartTimeTeacherService));

            container.RegisterType<IStatUniversityPartTimeTeacherService, StatUniversityPartTimeTeacherService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityPartTimeTeacherViewModel>), typeof(StatUniversityPartTimeTeacherService));

            container.RegisterType<IStatForeignTeacherService, StatForeignTeacherService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherViewModel>), typeof(StatForeignTeacherService));

            container.RegisterType<IStatForeignTeacherUniversityService, StatForeignTeacherUniversityService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherUniversityViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherUniversityViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherUniversityViewModel>), typeof(StatForeignTeacherUniversityService));

            container.RegisterType<ISirdRegularTeacherClassHourService, SirdRegularTeacherClassHourService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularTeacherClassHourViewModel>), typeof(SirdRegularTeacherClassHourService));

            container.RegisterType<ISirdUniversityRegularTeacherClassHourService, SirdUniversityRegularTeacherClassHourService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(SirdUniversityRegularTeacherClassHourService));

            container.RegisterType<IStatUniversityTeacherStudentRatioService, StatUniversityTeacherStudentRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityTeacherStudentRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityTeacherStudentRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityTeacherStudentRatioViewModel>), typeof(StatUniversityTeacherStudentRatioService));

            container.RegisterType<IStatUniversityRegularTeacherYearRatioService, StatUniversityRegularTeacherYearRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherYearRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(StatUniversityRegularTeacherYearRatioService));

            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRateService, SirdUniversityFullTeacherLvUpAndRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(SirdUniversityFullTeacherLvUpAndRateService));

            container.RegisterType<ISirdEmplotmentCounselorService, SirdEmplotmentCounselorService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdEmplotmentCounselorViewModel>), typeof(ReadOnlyAppReportService<SirdEmplotmentCounselorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdEmplotmentCounselorViewModel>), typeof(SirdEmplotmentCounselorService));

            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRateService, MoePrivateUniversityInsideRegularTeacherPayAndRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(MoePrivateUniversityInsideRegularTeacherPayAndRateService));

            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRateService, MoeUniversityOutsideRegularTeacherPayAndRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(MoeUniversityOutsideRegularTeacherPayAndRateService));

            container.RegisterType<ISirdUniversityOutsideTeacherAndRateService, SirdUniversityOutsideTeacherAndRateService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityOutsideTeacherAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(SirdUniversityOutsideTeacherAndRateService));

            container.RegisterType<ISirdUniversityUnqualifiedAcadDirectorService, SirdUniversityUnqualifiedAcadDirectorService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(SirdUniversityUnqualifiedAcadDirectorService));

            container.RegisterType<ISirdRegularResearchersService, SirdRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularResearchersViewModel>), typeof(SirdRegularResearchersService));

            container.RegisterType<ISirdUniversityRegularResearchersService, SirdUniversityRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularResearchersViewModel>), typeof(SirdUniversityRegularResearchersService));

            #endregion ��¾��

            #region ���s��

            container.RegisterType<ISirdIndustryCooperativeResearchProjectRatioService, SirdIndustryCooperativeResearchProjectRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIndustryCooperativeResearchProjectRatioViewModel>), typeof(ReadOnlyAppReportService<SirdIndustryCooperativeResearchProjectRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIndustryCooperativeResearchProjectRatioViewModel>), typeof(SirdIndustryCooperativeResearchProjectRatioService));

            container.RegisterType<ISirdIndustryCooperativeResearchProjectService, SirdIndustryCooperativeResearchProjectService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIndustryCooperativeResearchProjectViewModel>), typeof(ReadOnlyAppReportService<SirdIndustryCooperativeResearchProjectViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel>), typeof(SirdIndustryCooperativeResearchProjectService));

            container.RegisterType<ISirdPatentAndAuthorizedCountRatioService, SirdPatentAndAuthorizedCountRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdPatentAndAuthorizedCountRatioViewModel>), typeof(ReadOnlyAppReportService<SirdPatentAndAuthorizedCountRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdPatentAndAuthorizedCountRatioViewModel>), typeof(SirdPatentAndAuthorizedCountRatioService));

            container.RegisterType<ISirdIntellectualPropertyUseService, SirdIntellectualPropertyUseService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIntellectualPropertyUseViewModel>), typeof(ReadOnlyAppReportService<SirdIntellectualPropertyUseViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIntellectualPropertyUseViewModel>), typeof(SirdIntellectualPropertyUseService));

            container.RegisterType<ISirdRegularTeacherSurveyProjectFundsService, SirdRegularTeacherSurveyProjectFundsService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularTeacherSurveyProjectFundsViewModel>), typeof(ReadOnlyAppReportService<SirdRegularTeacherSurveyProjectFundsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularTeacherSurveyProjectFundsViewModel>), typeof(SirdRegularTeacherSurveyProjectFundsService));

            #endregion ���s��

            #region �հ���

            container.RegisterType<ISirdSchoolFeesChargesStandardsService, SirdSchoolFeesChargesStandardsService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdSchoolFeesChargesStandardsViewModel>), typeof(ReadOnlyAppReportService<SirdSchoolFeesChargesStandardsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdSchoolFeesChargesStandardsViewModel>), typeof(SirdSchoolFeesChargesStandardsService));

            container.RegisterType<ISirdTuitionTollCollegeService, SirdTuitionTollCollegeService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdTuitionTollCollegeViewModel>), typeof(ReadOnlyAppReportService<SirdTuitionTollCollegeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdTuitionTollCollegeViewModel>), typeof(SirdTuitionTollCollegeService));

            container.RegisterType<ISirdRequiredElectiveSubjectEarnService, SirdRequiredElectiveSubjectEarnService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(ReadOnlyAppReportService<SirdRequiredElectiveSubjectEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(SirdRequiredElectiveSubjectEarnService));

            container.RegisterType<ISirdGraduateEarnService, SirdGraduateEarnService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdGraduateEarnViewModel>), typeof(ReadOnlyAppReportService<SirdGraduateEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdGraduateEarnViewModel>), typeof(SirdGraduateEarnService));

            container.RegisterType<ISirdCoursesAndRatioService, SirdCoursesAndRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdCoursesAndRatioViewModel>), typeof(ReadOnlyAppReportService<SirdCoursesAndRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdCoursesAndRatioViewModel>), typeof(SirdCoursesAndRatioService));

            container.RegisterType<IStatLibaryService, StatLibaryService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryViewModel>), typeof(ReadOnlyAppReportService<StatLibaryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryViewModel>), typeof(StatLibaryService));

            container.RegisterType<IStatLibaryBookInforMationFundingService, StatLibaryBookInforMationFundingService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryBookInforMationFundingViewModel>), typeof(ReadOnlyAppReportService<StatLibaryBookInforMationFundingViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryBookInforMationFundingViewModel>), typeof(StatLibaryBookInforMationFundingService));

            container.RegisterType<IStatSchoolBuildingsAndAreaService, StatSchoolBuildingsAndAreaService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatSchoolBuildingsAndAreaViewModel>), typeof(ReadOnlyAppReportService<StatSchoolBuildingsAndAreaViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSchoolBuildingsAndAreaViewModel>), typeof(StatSchoolBuildingsAndAreaService));

            container.RegisterType<IStatStudentDormitoryService, StatStudentDormitoryService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentDormitoryViewModel>), typeof(ReadOnlyAppReportService<StatStudentDormitoryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentDormitoryViewModel>), typeof(StatStudentDormitoryService));

            container.RegisterType<IStatAccommodationStatusService, StatAccommodationStatusService>();
            container.RegisterType(typeof(IReadOnlyAppService<StatAccommodationStatusViewModel>), typeof(ReadOnlyAppReportService<StatAccommodationStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatAccommodationStatusViewModel>), typeof(StatAccommodationStatusService));

            container.RegisterType<ISirdAssistancesForStudentService, SirdAssistancesForStudentService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentViewModel>), typeof(SirdAssistancesForStudentService));

            container.RegisterType<ISirdAssistancesForStudentResourceService, SirdAssistancesForStudentResourceService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentResourceViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentResourceViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentResourceViewModel>), typeof(SirdAssistancesForStudentResourceService));

            container.RegisterType<IMoeTuitionsFeesWavierService, MoeTuitionsFeesWavierService>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeTuitionsFeesWavierViewModel>), typeof(ReadOnlyAppReportService<MoeTuitionsFeesWavierViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeTuitionsFeesWavierViewModel>), typeof(MoeTuitionsFeesWavierService));

            container.RegisterType<ISirdDirectorAndSupervisorListService, SirdDirectorAndSupervisorListService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdDirectorAndSupervisorListViewModel>), typeof(ReadOnlyAppReportService<SirdDirectorAndSupervisorListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdDirectorAndSupervisorListViewModel>), typeof(SirdDirectorAndSupervisorListService));

            container.RegisterType<ISirdIRWebsiteListService, SirdIRWebsiteListService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIRWebsiteListViewModel>), typeof(ReadOnlyAppReportService<SirdIRWebsiteListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIRWebsiteListViewModel>), typeof(SirdIRWebsiteListService));

            #endregion �հ���

            #region ���߰]��

            container.RegisterType<IAccountingCashFlowsStatementService, AccountingCashFlowsStatementService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingCashFlowsStatementViewModel>), typeof(ReadOnlyAppReportService<AccountingCashFlowsStatementViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingCashFlowsStatementViewModel>), typeof(AccountingCashFlowsStatementService));

            container.RegisterType<IAccountingTuitionsFeesIncomeService, AccountingTuitionsFeesIncomeService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingTuitionsFeesIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingTuitionsFeesIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingTuitionsFeesIncomeViewModel>), typeof(AccountingTuitionsFeesIncomeService));

            container.RegisterType<IAccountingBalanceSheetService, AccountingBalanceSheetService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingBalanceSheetViewModel>), typeof(ReadOnlyAppReportService<AccountingBalanceSheetViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingBalanceSheetViewModel>), typeof(AccountingBalanceSheetService));

            container.RegisterType<IAccountingFinanceUrlService, AccountingFinanceUrlService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceUrlViewModel>), typeof(AccountingFinanceUrlService));

            container.RegisterType<IAccountingPublicFinanceRatioService, AccountingPublicFinanceRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceRatioViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceRatioViewModel>), typeof(AccountingPublicFinanceRatioService));

            container.RegisterType<IAccountingPublicFinancialStatusFollowUpService, AccountingPublicFinancialStatusFollowUpService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinancialStatusFollowUpViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinancialStatusFollowUpViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinancialStatusFollowUpViewModel>), typeof(AccountingPublicFinancialStatusFollowUpService));

            #endregion ���߰]��

            #region �p�߰]��

            container.RegisterType<IAccountingPrivateCashFlowsStatementService, AccountingPrivateCashFlowsStatementService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCashFlowsStatementViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCashFlowsStatementViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCashFlowsStatementViewModel>), typeof(AccountingPrivateCashFlowsStatementService));

            //container.RegisterType<AccountingPrivateCashFlowsStatementController>(new InjectionConstructor(container.Resolve<IAccountingCashFlowsStatementService>("PrivateCashFlowsStatement")));

            container.RegisterType<IAccountingPrivateBalanceSheetService, AccountingPrivateBalanceSheetService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateBalanceSheetViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateBalanceSheetViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateBalanceSheetViewModel>), typeof(AccountingPrivateBalanceSheetService));

            //container.RegisterType<AccountingPrivateBalanceSheetController>(new InjectionConstructor(container.Resolve<IAccountingBalanceSheetService>("PrivateBalanceOfPayments")));

            container.RegisterType<IAccountingPrivateTuitionsFeesIncomeService, AccountingPrivateTuitionsFeesIncomeService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateTuitionsFeesIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateTuitionsFeesIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateTuitionsFeesIncomeViewModel>), typeof(AccountingPrivateTuitionsFeesIncomeService));

            //container.RegisterType<AccountingPrivateTuitionsFeesIncomeController>(new InjectionConstructor(container.Resolve<IAccountingTuitionsFeesIncomeService>("PrivateTuitionsFeesIncome")));

            container.RegisterType<IAccountingFinanceUrlService, AccountingFinanceUrlService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceUrlViewModel>), typeof(AccountingFinanceUrlService));

            container.RegisterType<IAccountingPrivateFinanceUrlService, AccountingPrivateFinanceUrlService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceUrlViewModel>), typeof(AccountingPrivateFinanceUrlService));

            //container.RegisterType<AccountingPrivateFinanceUrlController>(new InjectionConstructor(container.Resolve<IAccountingFinanceUrlService>("PrivateFinanceUrl")));

            container.RegisterType<IAccountingPrivateFinanceRatioService, AccountingPrivateFinanceRatioService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceRatioViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceRatioViewModel>), typeof(AccountingPrivateFinanceRatioService));

            container.RegisterType<IAccountingPrivateIncomeService, AccountingPrivateIncomeService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateIncomeViewModel>), typeof(AccountingPrivateIncomeService));

            container.RegisterType<IAccountingPrivateCurrentExpenditureService, AccountingPrivateCurrentExpenditureService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCurrentExpenditureViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCurrentExpenditureViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCurrentExpenditureViewModel>), typeof(AccountingPrivateCurrentExpenditureService));

            container.RegisterType<IAccountingPrivateCapitalExpendituresService, AccountingPrivateCapitalExpendituresService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCapitalExpendituresViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCapitalExpendituresViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCapitalExpendituresViewModel>), typeof(AccountingPrivateCapitalExpendituresService));

            container.RegisterType<IAccountingPrivateFinancialStatusFollowUpService, AccountingPrivateFinancialStatusFollowUpService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinancialStatusFollowUpViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinancialStatusFollowUpViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinancialStatusFollowUpViewModel>), typeof(AccountingPrivateFinancialStatusFollowUpService));

            container.RegisterType<IAccountingPrivateBalanceOfPaymentsService, AccountingPrivateBalanceOfPaymentsService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateBalanceOfPaymentsViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateBalanceOfPaymentsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateBalanceOfPaymentsViewModel>), typeof(AccountingPrivateBalanceOfPaymentsService));

            container.RegisterType<IAccountingPrivateFinanceRatioAndMonitoringIndicatorService, AccountingPrivateFinanceRatioAndMonitoringIndicatorService>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>), typeof(AccountingPrivateFinanceRatioAndMonitoringIndicatorService));

            #endregion �p�߰]��

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}