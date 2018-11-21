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
    public interface ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService : IFilterBaseService<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, ISirdUniversityFullTeacherAndForeignExpertAcadExchange>
    {
    }
}
