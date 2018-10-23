using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysStep : IRepository<SBRM_STEP>
    {
    }

    public interface ISysStepLog : IRepository<SBRM_STEP_LOG>
    {
    }
}
