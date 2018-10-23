using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface ICollegeTeacherGroup: IRepository<SYS_B_COL_TEA>
    {
    }

    public interface ICollegeTeacherGroupLog : IRepository<SYS_B_COL_TEA_LOG>
    {

    }
}
