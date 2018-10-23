using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportImportService : IService<ReportImportViewModel, SBR_REPORT_IMPORT, IReportImport>, IServiceLog<ReportImportViewModel, SBR_REPORT_IMPORT_LOG>
    {
    }
}
