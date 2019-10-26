using Infrastructure.WebExtension.Form.FormModel.Report;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using IP_Web.Domain.Research.OpenData;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public class ResearchServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectRatioViewModel>, ReadOnlyReportModel<SirdIndustryCooperativeResearchProjectRatioViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<ISirdIndustryCooperativeResearchProjectRatio, SirdIndustryCooperativeResearchProjectRatio>();
            container.RegisterType<ISirdIndustryCooperativeResearchProjectRatioService, SirdIndustryCooperativeResearchProjectRatioService>();
            container.RegisterType<SirdIndustryCooperativeResearchProjectRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIndustryCooperativeResearchProjectRatioViewModel>), typeof(ReadOnlyAppReportService<SirdIndustryCooperativeResearchProjectRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIndustryCooperativeResearchProjectRatioViewModel>), typeof(SirdIndustryCooperativeResearchProjectRatioService));

            container.RegisterType<IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectViewModel>, ReadOnlyReportModel<SirdIndustryCooperativeResearchProjectViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<ISirdIndustryCooperativeResearchProject, SirdIndustryCooperativeResearchProject>();
            container.RegisterType<ISirdIndustryCooperativeResearchProjectService, SirdIndustryCooperativeResearchProjectService>();
            container.RegisterType<SirdIndustryCooperativeResearchProjectDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIndustryCooperativeResearchProjectViewModel>), typeof(ReadOnlyAppReportService<SirdIndustryCooperativeResearchProjectViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel>), typeof(SirdIndustryCooperativeResearchProjectService));

            container.RegisterType<IReadOnlyReportModel<SirdPatentAndAuthorizedCountRatioViewModel>, ReadOnlyReportModel<SirdPatentAndAuthorizedCountRatioViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<ISirdPatentAndAuthorizedCountRatio, SirdPatentAndAuthorizedCountRatio>();
            container.RegisterType<ISirdPatentAndAuthorizedCountRatioService, SirdPatentAndAuthorizedCountRatioService>();
            container.RegisterType<SirdPatentAndAuthorizedCountRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdPatentAndAuthorizedCountRatioViewModel>), typeof(ReadOnlyAppReportService<SirdPatentAndAuthorizedCountRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdPatentAndAuthorizedCountRatioViewModel>), typeof(SirdPatentAndAuthorizedCountRatioService));

            container.RegisterType<IReadOnlyReportModel<SirdIntellectualPropertyUseViewModel>, ReadOnlyReportModel<SirdIntellectualPropertyUseViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<ISirdIntellectualPropertyUse, SirdIntellectualPropertyUse>();
            container.RegisterType<ISirdIntellectualPropertyUseService, SirdIntellectualPropertyUseService>();
            container.RegisterType<SirdIntellectualPropertyUseDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIntellectualPropertyUseViewModel>), typeof(ReadOnlyAppReportService<SirdIntellectualPropertyUseViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIntellectualPropertyUseViewModel>), typeof(SirdIntellectualPropertyUseService));

            container.RegisterType<IReadOnlyReportModel<SirdRegularTeacherSurveyProjectFundsViewModel>, ReadOnlyReportModel<SirdRegularTeacherSurveyProjectFundsViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<ISirdRegularTeacherSurveyProjectFunds, SirdRegularTeacherSurveyProjectFunds>();
            container.RegisterType<ISirdRegularTeacherSurveyProjectFundsService, SirdRegularTeacherSurveyProjectFundsService>();
            container.RegisterType<SirdRegularTeacherSurveyProjectFundsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularTeacherSurveyProjectFundsViewModel>), typeof(ReadOnlyAppReportService<SirdRegularTeacherSurveyProjectFundsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularTeacherSurveyProjectFundsViewModel>), typeof(SirdRegularTeacherSurveyProjectFundsService));
        }
    }
}