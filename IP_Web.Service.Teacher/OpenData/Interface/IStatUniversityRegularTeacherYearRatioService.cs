using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData.Interface
{
    public interface IStatUniversityRegularTeacherYearRatioService : IFilterBaseService<StatUniversityRegularTeacherYearRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, IStatUniversityRegularTeacherYearRatio>
    {
    }
}
