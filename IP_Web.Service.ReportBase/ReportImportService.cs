using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System.Linq;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.ReportBase
{
    public class ReportImportService : ServiceBase<ReportImportViewModel, SBR_REPORT_IMPORT, ReportImport, SBR_REPORT_IMPORT_LOG>, IReportImportService
    {
        public ReportImportService()
            : this(new ReportImport(), new ReportImportLog())
        {
        }

        public ReportImportService(ReportImport rptgroup, ReportImportLog log)
            : base(rptgroup, log)
        { }

        public override IResult Validation(ReportImportViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}