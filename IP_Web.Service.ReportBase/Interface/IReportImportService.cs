using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportImportService : IService<ReportImportViewModel, SBR_REPORT_IMPORT, IReportImport>, IServiceLog<ReportImportViewModel, SBR_REPORT_IMPORT_LOG>
    {
    }
}