using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysNotice : IRepository<SYS_B_NOTICE>
    {

    }

    public interface ISysNoticeLog : IRepository<SYS_B_NOTICE_LOG>
    {
    }
}
