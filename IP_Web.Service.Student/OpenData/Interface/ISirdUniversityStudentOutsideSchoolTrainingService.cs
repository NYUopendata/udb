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
    public interface ISirdUniversityStudentOutsideSchoolTrainingService : IFilterBaseService<SirdUniversityStudentOutsideSchoolTrainingViewModel, OPENDATA_S_SIRD_UNIVERSITY_STUDENT_OUTSIDE_SCHOOL_TRAINING_REPORT_VIEW, ISirdUniversityStudentOutsideSchoolTraining>
    {
    }
}
