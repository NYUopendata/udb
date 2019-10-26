using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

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

        public override IResult Validation(SysPeriodViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}