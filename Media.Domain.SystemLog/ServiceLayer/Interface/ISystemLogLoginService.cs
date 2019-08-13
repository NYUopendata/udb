using IP_Web.Domain.Service.Interface;
using Media.Domain.SystemLog.ServiceLayer.ViewModel;

namespace Media.Domain.SystemLog.ServiceLayer.Interface
{
    public interface ISystemLogLoginService : IReadOnlyReportService<SystemLogLoginViewModel>
    {
    }
}