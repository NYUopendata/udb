using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase
{
    public class RptGeoupService : ServiceBase<ReportGroupViewModel, SBR_REPORT_GROUP, ReportGroup, SBR_REPORT_GROUP_LOG>, IReportGroupService
    {
        public RptGeoupService()
            : this(new ReportGroup(), new ReportGroupLog())
        {

        }
        public RptGeoupService(ReportGroup rptgroup, ReportGroupLog log)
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

		public override IResult Validation(ReportGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if(Validationresult.InnerResults.Count==0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}
