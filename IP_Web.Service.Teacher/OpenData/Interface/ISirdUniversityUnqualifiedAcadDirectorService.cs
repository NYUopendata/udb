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
    public interface ISirdUniversityUnqualifiedAcadDirectorService : IFilterBaseService<SirdUniversityUnqualifiedAcadDirectorViewModel, OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW, ISirdUniversityUnqualifiedAcadDirector>
    {
    }
}
