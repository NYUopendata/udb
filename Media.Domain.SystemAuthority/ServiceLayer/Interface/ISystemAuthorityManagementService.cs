using IP_Web.Domain.Service.Interface;
using Media.Domain.SystemAuthority.ServiceLayer.ViewModel;

namespace Media.Domain.SystemAuthority.ServiceLayer.Interface
{
    public interface ISystemAuthorityManagementService : IReadOnlyReportService<SystemAuthorityManagementViewModel>
    {
    }
}