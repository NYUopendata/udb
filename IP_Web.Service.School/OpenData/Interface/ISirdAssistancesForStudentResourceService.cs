using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.School.OpenData.ViewModel;

namespace IP_Web.Service.School.OpenData.Interface
{
    public interface ISirdAssistancesForStudentResourceService : IReadOnlyReportService<SirdAssistancesForStudentResourceViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}