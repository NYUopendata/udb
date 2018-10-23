using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysPeriod: IRepository<SYS_B_PERIOD>
    {
    }

    public interface ISysPeriodLog : IRepository<SYS_B_PERIOD_LOG>
    {
    }
}
