using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface ICollege : IRepository<SYS_B_COLLEGE>
    {
    }

    public interface ICollegeLog : IRepository<SYS_B_COLLEGE_LOG>
    {

    }
}
