using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class SysSystemDetailService : ServiceBase<SysSystemDetailViewModel, SYS_SYSTEM_DET, SysSystemDetail, SYS_SYSTEM_DET_LOG>, ISysSystemDetailService
    {
        public SysSystemDetailService()
            : this(new SysSystemDetail(), new SysSystemDetailLog())
        {
        }

        public SysSystemDetailService(SysSystemDetail obj, SysSystemDetailLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SysSystemDetailViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}