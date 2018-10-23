using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysFunction : IRepository<SYS_B_FUNCTION>
    {
    }

    public interface ISysFunctionLog : IRepository<SYS_B_FUNCTION_LOG>
    {
    }
}
