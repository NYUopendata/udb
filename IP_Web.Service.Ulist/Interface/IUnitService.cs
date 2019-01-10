using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IUnitService : IService<UnitViewModel, SYS_B_UNIT, IUnit>, IServiceLog<UnitViewModel, SYS_B_UNIT_LOG>
    {
    }
}