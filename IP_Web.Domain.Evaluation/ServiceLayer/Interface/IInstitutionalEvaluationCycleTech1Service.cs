using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Evaluation.ServiceLayer.Interface
{
    public interface IInstitutionalEvaluationCycleTech1Service : IReadOnlyReportService<InstitutionalEvaluationCycleTech1ViewModel>, IReportTourCard<InstitutionalEvaluationCycleTech1ViewModel>
    {
    }
}