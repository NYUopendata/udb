using IP_Web.Damain.Service.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;

namespace IP_Web.Service.Teacher.OpenData.Interface
{
    public interface IStatUniversityRegularTeacherYearRatioService : IReadOnlyReportService<StatUniversityRegularTeacherYearRatioViewModel>, IReportBaseSetting
    {
    }
}