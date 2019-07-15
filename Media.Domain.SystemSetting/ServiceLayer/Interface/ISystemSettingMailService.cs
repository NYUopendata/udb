using IP_Web.Domain.Service.Interface;
using Media.Domain.SystemSetting.ServiceLayer.ViewModel;

namespace Media.Domain.SystemSetting.ServiceLayer.Interface
{
    public interface ISystemSettingMailService : IReadOnlyReportService<SystemSettingMailViewModel>
    {
    }
}