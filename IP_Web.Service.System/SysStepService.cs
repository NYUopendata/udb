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
    public  class SysStepService : ServiceBase<SysStepViewModel, SBRM_STEP, SysStep, SBRM_STEP_LOG>, ISysStepService
    {
        public SysStepService()
            : this(new SysStep(), new SysStepLog())
        {

        }
        public SysStepService(SysStep obj, SysStepLog log)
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

		public override IResult Validation(SysStepViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
