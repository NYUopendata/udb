using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Evaluation.ServiceLayer.Interface
{
    public interface IInstitutionalEvaluationCycle1Service : IReadOnlyReportService<InstitutionalEvaluationCycleViewModel>, IReportTourCard<InstitutionalEvaluationCycleViewModel>
    {
        string GetFinUrlUpdateTime();
    }
}