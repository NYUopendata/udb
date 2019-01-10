using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;

namespace IP_Web.Service.System.Interface
{
    public interface ISysFunctionService : IService<SysFunctionViewModel, SYS_B_FUNCTION, ISysFunction>
    {
    }
}