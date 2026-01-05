using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Evaluation.ServiceLayer.Interface
{
    public interface IInstitutionalEvaluationCycleTech2Service : IReadOnlyReportService<InstitutionalEvaluationCycleTech2ViewModel>, IReportTourCard<InstitutionalEvaluationCycleTech2ViewModel>
    {
    }
}