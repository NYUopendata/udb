using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class SysStepService : ServiceBase<SysStepViewModel, SBRM_STEP, SysStep, SBRM_STEP_LOG>, ISysStepService
    {
        public SysStepService()
            : this(new SysStep(), new SysStepLog())
        {
        }

        public SysStepService(SysStep obj, SysStepLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SysStepViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}