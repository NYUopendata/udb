using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IReportImportErrorService : IService<ReportImportErrorViewModel, SBR_IMPORT_ERROR, IReportImportError>
    {
    }
}
