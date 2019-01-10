using IP_Web.Damain.Helper.Result;
using IP_Web.Damain.Helper.Result.Interface;
using IP_Web.Damain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;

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

        public override IResult Validation(SysSystemDetailViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}