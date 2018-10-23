using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface IUniversity : IRepository<SYS_B_UNIVERSITY>
    {
    }

    public interface IUniversityLog : IRepository<SYS_B_UNIVERSITY_LOG>
    {
    }

}
