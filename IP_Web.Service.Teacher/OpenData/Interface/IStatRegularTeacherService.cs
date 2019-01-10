using IP_Web.Damain.Service.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;

namespace IP_Web.Service.Teacher.OpenData.Interface
{
    public interface IStatRegularTeacherService : IReadOnlyReportService<StatRegularTeacherViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}