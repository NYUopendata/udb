using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Teacher.ServiceLayer.Interface
{
    public interface ISirdPrivateUniversityBackPayService : IReadOnlyReportService<SirdPrivateUniversityBackPayViewModel>, IReportTourCard<SirdPrivateUniversityBackPayViewModel>
    {
    }
}