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
    public interface IDepartmentTeacherGroupService: IService<DepartmentTeacherGroupViewModel, SYS_B_DEP_TEA, IDepartmentTeacherGroup>, IServiceLog<DepartmentTeacherGroupViewModel, SYS_B_DEP_TEA_LOG>
    {
    }
}
