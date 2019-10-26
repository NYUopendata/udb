using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class SysFileService : ServiceBase<SysFileViewModel, SYS_B_FILE, SysFile, SYS_B_FILE_LOG>, ISysFileService
    {
        public SysFileService()
            : this(new SysFile(), new SysFileLog())
        {
        }

        public SysFileService(SysFile obj, SysFileLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SysFileViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}