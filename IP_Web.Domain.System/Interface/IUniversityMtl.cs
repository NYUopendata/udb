using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface IUniversityMtl : IRepository<SBRD_UNIVERSITY_MTL>
    {
    }

    public interface IUniversityMtlLog : IRepository<SBRD_UNIVERSITY_MTL_LOG>
    {
    }
}
