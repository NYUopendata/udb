using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface ISirdContinuingEducationAndExchangeStudentService : IReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel>, IReportTourCard, IReportBaseSetting
    {
    }
}