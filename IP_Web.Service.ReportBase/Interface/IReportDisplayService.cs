using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportDisplayService : IService<ReportDisplayViewModel, SBR_REPORT_DISPLAY, IReportDisplay>, IServiceLog<ReportDisplayViewModel, SBR_REPORT_DISPLAY_LOG>
    {
        string GroupType { get; }
        string GetReportName(string ControllerName);
    }
}