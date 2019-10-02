using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;

namespace IP_Web.Domain.School.ServiceLayer.Interface
{
    public interface ISirdTuitionTollCollegeService : IReadOnlyReportService<SirdTuitionTollCollegeViewModel>, IReportTourCard<SirdTuitionTollCollegeViewModel>
    {
    }
}