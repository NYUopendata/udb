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
    public interface ISirdUniversityParticipationService : IFilterBaseService<SirdUniversityParticipationViewModel, OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW, ISirdUniversityParticipation>
    {
    }
}
