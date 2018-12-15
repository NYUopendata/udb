using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface ISysUserService : IService<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        bool IsUniversity(string userKey);

        string GetUserGroupUniversity(string userKey);

        Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedUserFunctionList(Expression<Func<SYS_B_USER, bool>> whereCondition);

        bool IsExistUser(string UserId, string Password);

        Result SendPasswordMail(string UserId);

        Result SendAlarmNotify(string UserId);

        Result ChangePassword(string UserId, string OldPassword, string NewPassword, string ConfirmPassword);
    }
}