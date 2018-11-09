using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override IResult Validation(ReportImportErrorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
