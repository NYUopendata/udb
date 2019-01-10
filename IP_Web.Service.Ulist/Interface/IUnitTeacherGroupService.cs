using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IUnitTeacherGroupService : IService<UnitTeacherGroupViewModel, SYS_B_UNI_TEA, IUnitTeacherGroup>, IServiceLog<UnitTeacherGroupViewModel, SYS_B_UNI_TEA_LOG>
    {
    }
}