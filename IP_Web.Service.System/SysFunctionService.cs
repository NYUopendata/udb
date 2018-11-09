using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using IP_Web.ReportBase.ExecuteResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class SysFunctionService : ServiceBase<SysFunctionViewModel, SYS_B_FUNCTION, SysFunction, SYS_B_FUNCTION_LOG>, ISysFunctionService
    {
        public SysFunctionService()
            : this(new SysFunction(), new SysFunctionLog())
        {

        }
        public SysFunctionService(SysFunction obj, SysFunctionLog log)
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

		public override IResult Validation(SysFunctionViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
