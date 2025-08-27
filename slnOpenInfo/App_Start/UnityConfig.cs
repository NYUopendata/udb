using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Service.Report;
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
using OpenData.App_Start.ReportService;
using Infrastructure.Helper.Password.Interface;
using Infrastructure.Helper.Password;
using IP_Web.Domain.ReportVerification;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Domain.ReportBase;
using System.Data;
using Unity.Injection;
using System.Configuration;
using System.Data.SqlClient;
using IP_Web.Service.ReportBase.Specifications;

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
            container.RegisterFactory<IDbConnection>(c =>
            new SqlConnection(ConfigurationManager.ConnectionStrings["IP_Conn"].ConnectionString));
            //container.RegisterType<IUserStore<HeipUser>, UserStore<HeipUser>>(new InjectionConstructor(typeof(ApplicationDbContext)));
            container.RegisterType<IUserStore<HeipUser>, HeipUserStore>();
            container.RegisterType<HeipSignInManager>();
            container.RegisterType<HeipUserManager>();

            container.RegisterSingleton<IStatIscedService, StatIscedService>();
            container.RegisterSingleton<IAreaSchoolService, AreaSchoolService>();
            container.RegisterSingleton<IEduSystemService, EduSystemService>();
            container.RegisterSingleton<IUniversitybyEduSystemService, UniversitybyEduSystemService>();
            container.RegisterSingleton<IUniversitybyISCEDService, UniversitybyISCEDService>();
            container.RegisterType<IReportOperatorService, ReportOperatorService>(TypeLifetime.Transient);
            container.RegisterType<IReportDisplayService, ReportDisplayService>(TypeLifetime.Transient);
            container.RegisterType<IReportDisplayFormService, ReportDisplayFormService>(TypeLifetime.Transient);
            container.RegisterType<IReportDisplayForm, ReportDisplayForm>(TypeLifetime.Transient);
            
            container.RegisterType<IPasswordGenerator, PasswordGenerator>(TypeLifetime.Transient);
            container.RegisterType<ISysSequenceService, SysSequenceService>(TypeLifetime.Transient);
            container.RegisterType(typeof(CurrentStateSpecification<>), TypeLifetime.Singleton);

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

            container.RegisterType<ISysComboBoxTypeService, SysComboBoxTypeService>(TypeLifetime.Transient);
            container.RegisterType<ISysComboBoxListService, SysComboBoxListService>(TypeLifetime.Transient);
            container.RegisterType<IQcTExpertiseErrorService, QcTExpertiseErrorService>(TypeLifetime.Transient);
            container.RegisterType<IQcTeacherExpertiseService, QcTeacherExpertiseService>(TypeLifetime.Transient);

            container.RegisterType<IReportDisplayContactService, ReportDisplayContactService>(TypeLifetime.Transient);
            container.RegisterType<IReportDisplayService, ReportDisplayService>(TypeLifetime.Transient);
            container.RegisterType<IReportGroupService, RptGeoupService>(TypeLifetime.Transient);
            container.RegisterType<IReportImportService, ReportImportService>(TypeLifetime.Transient);
            container.RegisterType<IReportOperatorService, ReportOperatorService>(TypeLifetime.Transient);

            container.RegisterType<IQaOpenDataStatAuditForm, QaOpenDataStatAuditForm>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataStatFormLog, QaOpenDataStatFormLog>(TypeLifetime.Transient);
            container.RegisterType<ISysFileService, SysFileService>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataStatFormAuditService, QaOpenDataStatFormAuditService>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataCurrentStatus, QaOpenDataCurrentStatus>(TypeLifetime.Transient);
            
            container.RegisterType<IQaOpenDataCurrentStatusService, QaOpenDataCurrentStatusService>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataStatAuditResult, QaOpenDataStatAuditResult>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataStatAuditResultLog, QaOpenDataStatAuditResultLog>(TypeLifetime.Transient);
            container.RegisterType<IQaOpenDataStatAuditResultService, QaOpenDataStatAuditResultService>(TypeLifetime.Transient);
            container.RegisterType<IQaOpendataStatAuditSignatureService, QaOpendataStatAuditSignatureService>(TypeLifetime.Transient);

            container.RegisterType<IAccountingWebService, AccountingWebService>(TypeLifetime.Transient);

            //container.RegisterType(typeof(IService<>), typeof(ServiceBase<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, QaOpenDataCurrentStatus>), TypeLifetime.Scoped);

            #endregion ���x

            container.RegisterType(typeof(IReadOnlyAppService<>), typeof(ReadOnlyAppReportService<>), TypeLifetime.Transient);
            container.RegisterType(typeof(IStatCardAppService<>), typeof(StatCardAppService<>), TypeLifetime.Transient);
            container.RegisterType(typeof(IReadOnlyReportService<>), typeof(ReadOnlyReportService<>), TypeLifetime.Transient);

            StudentServiceConfig.RegisterService(container);
            TeacherServiceConfig.RegisterService(container);
            SchoolServiceConfig.RegisterService(container);
            ResearchServiceConfig.RegisterService(container);
            EvaluationServiceConfig.RegisterService(container);
            PublicAccountingServiceConfig.RegisterService(container);
            PrivateAccountingServiceConfig.RegisterService(container);

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}