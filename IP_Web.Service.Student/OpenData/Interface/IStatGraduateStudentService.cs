using IP_Web.Damain.Service.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface IStatGraduateStudentService : IReadOnlyReportService<StatGraduateStudentViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}