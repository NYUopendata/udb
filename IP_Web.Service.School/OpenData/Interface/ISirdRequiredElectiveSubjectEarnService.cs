using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.School.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.School.OpenData.Interface
{
    public interface ISirdRequiredElectiveSubjectEarnService : IFilterBaseService<SirdRequiredElectiveSubjectEarnViewModel, OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, ISirdRequiredElectiveSubjectEarn>
    {
    }
}
