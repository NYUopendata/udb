using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ExecuteResult;

namespace IP_Web.Service.System
{
    public class SysPeriodService : ServiceBase<SysPeriodViewModel, SYS_B_PERIOD, SysPeriod, SYS_B_PERIOD_LOG>, ISysPeriodService
    {
        public SysPeriodService()
            : this(new SysPeriod(), new SysPeriodLog())
        {

        }
        public SysPeriodService(SysPeriod obj, SysPeriodLog log)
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

		public override IResult Validation(SysPeriodViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
