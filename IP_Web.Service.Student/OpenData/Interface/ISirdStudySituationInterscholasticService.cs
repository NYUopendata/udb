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
    public interface ISirdStudySituationInterscholasticService : IFilterBaseService<SirdStudySituationInterscholasticViewModel, OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW, ISirdStudySituationInterscholastic>
    {
    }
}
