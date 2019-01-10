using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Helper.Result.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;

namespace IP_Web.Service.ReportVerification
{
    public class ReportImportErrorService : ServiceBase<ReportImportErrorViewModel, SBR_IMPORT_ERROR, ReportImportError, SBR_IMPORT_ERROR_LOG>, IReportImportErrorService
    {
        public ReportImportErrorService()
            : this(new ReportImportError(), new ReportImportErrorLog())
        {
        }

        public ReportImportErrorService(ReportImportError obj, ReportImportErrorLog log)
            : base(obj, log)
        { }

        public override IResult Validation(ReportImportErrorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}