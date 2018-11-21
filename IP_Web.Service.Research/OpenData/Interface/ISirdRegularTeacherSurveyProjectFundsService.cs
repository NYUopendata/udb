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
    public interface ISirdRegularTeacherSurveyProjectFundsService : IFilterBaseService<SirdRegularTeacherSurveyProjectFundsViewModel, OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, ISirdRegularTeacherSurveyProjectFunds>
    {
    }
}
