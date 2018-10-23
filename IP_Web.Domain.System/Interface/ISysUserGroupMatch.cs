using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysUserGroupMatch : IRepository<SYS_B_USER_GROUP_MATCH>
    {
    }

    public interface ISysUserGroupMatchLog : IRepository<SYS_B_USER_GROUP_MATCH_LOG>
    {
    }
}
