using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IDepartmentTeacherGroupService : IService<DepartmentTeacherGroupViewModel, SYS_B_DEP_TEA, IDepartmentTeacherGroup>, IServiceLog<DepartmentTeacherGroupViewModel, SYS_B_DEP_TEA_LOG>
    {
    }
}