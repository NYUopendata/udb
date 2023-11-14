using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Student.ServiceLayer.Interface
{
    public interface IStatDropOutStudent_NewService : IReadOnlyReportService<StatDropOutStudent_NewViewModel>, IReportTourCard<StatDropOutStudent_NewViewModel>
    {
    }
}