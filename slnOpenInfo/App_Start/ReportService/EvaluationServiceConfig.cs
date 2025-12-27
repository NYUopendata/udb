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
            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycle1ViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycle1ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycle1, InstitutionalEvaluationCycle1>();
            container.RegisterType<IInstitutionalEvaluationCycle1Service, InstitutionalEvaluationCycle1Service>();
            container.RegisterType<InstitutionalEvaluationCycle1DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycle1ViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycle1ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycle1ViewModel>), typeof(InstitutionalEvaluationCycle1Service));

            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycle2ViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycle2ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycle2, InstitutionalEvaluationCycle2>();
            container.RegisterType<IInstitutionalEvaluationCycle2Service, InstitutionalEvaluationCycle2Service>();
            container.RegisterType<InstitutionalEvaluationCycle2DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycle2ViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycle2ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycle2ViewModel>), typeof(InstitutionalEvaluationCycle2Service));

            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycle3ViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycle3ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycle3, InstitutionalEvaluationCycle3>();
            container.RegisterType<IInstitutionalEvaluationCycle3Service, InstitutionalEvaluationCycle3Service>();
            container.RegisterType<InstitutionalEvaluationCycle3DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycle3ViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycle3ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycle3ViewModel>), typeof(InstitutionalEvaluationCycle3Service));

            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycleTech1ViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycleTech1ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycleTech1, InstitutionalEvaluationCycleTech1>();
            container.RegisterType<IInstitutionalEvaluationCycleTech1Service, InstitutionalEvaluationCycleTech1Service>();
            container.RegisterType<InstitutionalEvaluationCycleTech1DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycleTech1ViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycleTech1ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycleTech1ViewModel>), typeof(InstitutionalEvaluationCycleTech1Service));

            container.RegisterType<IReadOnlyReportModel<InstitutionalEvaluationCycleTech2ViewModel>, ReadOnlyReportModel<InstitutionalEvaluationCycleTech2ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IInstitutionalEvaluationCycleTech2, InstitutionalEvaluationCycleTech2>();
            container.RegisterType<IInstitutionalEvaluationCycleTech2Service, InstitutionalEvaluationCycleTech2Service>();
            container.RegisterType<InstitutionalEvaluationCycleTech2DefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<InstitutionalEvaluationCycleTech2ViewModel>), typeof(ReadOnlyAppReportService<InstitutionalEvaluationCycleTech2ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<InstitutionalEvaluationCycleTech2ViewModel>), typeof(InstitutionalEvaluationCycleTech2Service));

        }
    }
}
