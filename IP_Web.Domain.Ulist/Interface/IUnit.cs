using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface IUnit: IRepository<SYS_B_UNIT>
    {
    }

    public interface IUnitLog : IRepository<SYS_B_UNIT_LOG>
    {
    }

}
