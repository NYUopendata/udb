using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysUserFuctionGroup : IRepository<SYS_B_USER_GROUP_FUNCTION>
    {
    }

    public interface ISysUserFuctionGroupLog : IRepository<SYS_B_USER_GROUP_FUNCTION_LOG>
    {
    }
}
