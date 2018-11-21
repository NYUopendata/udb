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
    public interface ISirdRegularTeacherClassHourService : IFilterBaseService<SirdRegularTeacherClassHourViewModel, OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW, ISirdRegularTeacherClassHour>
    {

    }
}
