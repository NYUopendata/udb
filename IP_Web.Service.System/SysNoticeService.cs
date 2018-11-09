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
    public class SysNoticeService : ServiceBase<SysNoticeViewModel, SYS_B_NOTICE, SysNotice, SYS_B_NOTICE_LOG>, ISysNoticeService
    {
        public SysNoticeService()
            : this(new SysNotice(), new SysNoticeLog())
        {

        }
        public SysNoticeService(SysNotice obj, SysNoticeLog log)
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

		public override IResult Validation(SysNoticeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
