using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseInterface;
using IP_Web.Service.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class SysUserFunctionGroupService : ServiceBase<SysUserFunctionGroupViewModel, SYS_B_USER_GROUP_FUNCTION, SysUserFunctionGroup, SYS_B_USER_GROUP_FUNCTION_LOG>, ISysUserFunctionGroupService
    {
        public SysUserFunctionGroupService()
            : this(new SysUserFunctionGroup(), new SysUserFunctionGroupLog())
        {

        }
        public SysUserFunctionGroupService(SysUserFunctionGroup obj, SysUserFunctionGroupLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SysUserFunctionGroupViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
