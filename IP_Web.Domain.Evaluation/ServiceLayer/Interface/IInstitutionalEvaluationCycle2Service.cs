using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Evaluation.ServiceLayer.Interface
{
    public interface IInstitutionalEvaluationCycle2Service : IReadOnlyReportService<InstitutionalEvaluationCycle2ViewModel>, IReportTourCard<InstitutionalEvaluationCycle2ViewModel>
    {
    }
}