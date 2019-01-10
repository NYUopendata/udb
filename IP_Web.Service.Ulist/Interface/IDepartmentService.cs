using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IDepartmentService : IService<DepartmentViewModel, SYS_B_DEPARTMENT, IDepartment>, IServiceLog<DepartmentViewModel, SYS_B_DEPARTMENT_LOG>
    {
    }
}