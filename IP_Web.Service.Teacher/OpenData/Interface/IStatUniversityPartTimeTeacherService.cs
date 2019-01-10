using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Teacher.OpenData.ViewModel;

namespace IP_Web.Service.Teacher.OpenData.Interface
{
    public interface IStatUniversityPartTimeTeacherService : IReadOnlyReportService<StatUniversityPartTimeTeacherViewModel>, IReportBaseSetting
    {
    }
}