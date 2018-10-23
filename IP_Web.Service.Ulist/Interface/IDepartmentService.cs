using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Ulist.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IDepartmentService : IService<DepartmentViewModel, SYS_B_DEPARTMENT, IDepartment>, IServiceLog<DepartmentViewModel, SYS_B_DEPARTMENT_LOG>
    {
    }
}
