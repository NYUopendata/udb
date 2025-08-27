using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Evaluation.OpenData;
using IP_Web.Domain.Evaluation.OpenData.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer;
using IP_Web.Domain.Evaluation.ServiceLayer.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public sealed class EvaluationServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycleViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycleViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycle1, InstitutionalEvaluationCycle1>();
            container.RegisterType<IInstitutionalEvaluationCycle1Service, InstitutionalEvaluationCycle1Service>();
            container.RegisterType<InstitutionalEvaluationCycle1DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycleViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycleViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycleViewModel>), typeof(InstitutionalEvaluationCycle1Service));

        }
    }
}