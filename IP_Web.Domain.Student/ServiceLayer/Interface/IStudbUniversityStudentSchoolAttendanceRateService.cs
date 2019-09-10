using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Student.ServiceLayer.Interface
{
    public interface IStudbUniversityStudentSchoolAttendanceRateService : IReadOnlyReportService<StudbUniversityStudentSchoolAttendanceRateViewModel>, IReportTourCard<StudbUniversityStudentSchoolAttendanceRateViewModel>
    {
    }
}