using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Research.OpenData.Interface
{
    public interface ISirdRegularTeacherActivitiesService : IFilterBaseService<SirdRegularTeacherActivitiesViewModel, OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW, ISirdRegularTeacherActivities>
    {
    }
}
