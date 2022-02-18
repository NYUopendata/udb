using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Teacher.ServiceLayer.Interface
{
    public interface IStatUniversityPartTimeTeacherHourlyFeeService : IReadOnlyReportService<StatUniversityPartTimeTeacherHourlyFeeViewModel>,IReportTourCard<StatUniversityPartTimeTeacherHourlyFeeViewModel>
    {
    }
}