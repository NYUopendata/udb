using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Evaluation.ServiceLayer.Interface
{
    public interface IInstitutionalEvaluationCycle3Service : IReadOnlyReportService<InstitutionalEvaluationCycle3ViewModel>, IReportTourCard<InstitutionalEvaluationCycle3ViewModel>
    {
    }
}