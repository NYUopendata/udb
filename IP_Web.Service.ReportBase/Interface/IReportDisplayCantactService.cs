using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportDisplayCantactService : IService<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT, IReportDisplayContact>, IServiceLog<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT_LOG>
    {
    }
}