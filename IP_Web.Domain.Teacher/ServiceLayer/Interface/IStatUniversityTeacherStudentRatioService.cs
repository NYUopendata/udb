using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Teacher.ServiceLayer.Interface
{
    public interface IStatUniversityTeacherStudentRatioService : IReadOnlyReportService<StatUniversityTeacherStudentRatioViewModel>, IReportTourCard<StatUniversityTeacherStudentRatioViewModel>
    {
    }
}