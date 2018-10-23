using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.OpenData.Interface
{
    public interface IStatUniversityStudent: 
        IRepository<OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW>
    {
    }
}
