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
    public class SysSystemDetailService : ServiceBase<SysSystemDetailViewModel, SYS_SYSTEM_DET, SysSystemDetail, SYS_SYSTEM_DET_LOG>, ISysSystemDetailServicecs
    {
        public SysSystemDetailService()
            : this(new SysSystemDetail(), new SysSystemDetailLog())
        {

        }
        public SysSystemDetailService(SysSystemDetail obj, SysSystemDetailLog log)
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

		public override IResult Validation(SysSystemDetailViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
