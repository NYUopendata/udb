using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface IStudbUniversityStudentSchoolAttendanceRateService : IFilterBaseService<StudbUniversityStudentSchoolAttendanceRateViewModel, OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW, IStudbUniversityStudentSchoolAttendanceRate>
    {
    }
}
