using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface IDepartment : IRepository<SYS_B_DEPARTMENT>
    {
    }

    public interface IDepartmentLog: IRepository<SYS_B_DEPARTMENT_LOG>
    {

    }
}
