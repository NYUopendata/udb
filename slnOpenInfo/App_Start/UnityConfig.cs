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
using IP_Web.Extension.Password.Interface;
using IP_Web.Extension;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using OpenData.App_Start.ReportService;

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

            container.RegisterType(typeof(IReadOnlyAppService<>), typeof(ReadOnlyAppReportService<>), TypeLifetime.Scoped);
            container.RegisterType(typeof(IStatCardAppService<>), typeof(StatCardAppService<>), TypeLifetime.Scoped);
            container.RegisterType(typeof(IReadOnlyReportService<>), typeof(ReadOnlyReportService<>), TypeLifetime.Scoped);

            StudentServiceConfig.RegisterService(container);
            TeacherServiceConfig.RegisterService(container);
            SchoolServiceConfig.RegisterService(container);
            ResearchServiceConfig.RegisterService(container);
            PublicAccountingServiceConfig.RegisterService(container);
            PrivateAccountingServiceConfig.RegisterService(container);

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}