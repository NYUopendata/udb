using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase.ExecuteResult;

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

		public override IResult Validation(ReportImportViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}
