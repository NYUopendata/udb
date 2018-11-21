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
    public interface ISirdDirectorAndSupervisorListService : IFilterBaseService<SirdDirectorAndSupervisorListViewModel, OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW, ISirdDirectorAndSupervisorList>
    {
    }
}
