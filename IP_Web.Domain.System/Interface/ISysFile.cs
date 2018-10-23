using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface ISysFile : IRepository<SYS_B_FILE>
    {
         bool HasSignatureFile(Expression<Func<SYS_B_FILE, bool>> whereCondition);
    }

    public interface ISysFileLog : IRepository<SYS_B_FILE_LOG>
    {
    }
}
