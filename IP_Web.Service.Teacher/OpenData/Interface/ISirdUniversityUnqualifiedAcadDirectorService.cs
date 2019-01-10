using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;

namespace IP_Web.Service.Teacher.OpenData.Interface
{
    public interface ISirdUniversityUnqualifiedAcadDirectorService : IReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>, IReportBaseSetting
    {
    }
}