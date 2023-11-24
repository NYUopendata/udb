using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using IP_Web.Service.System.Commands;

namespace IP_Web.Service.System.Interface
{
    public interface ISysUserService : IService<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        bool IsUniversity(string userKey);

        string GetUserGroupUniversity(string userKey);

        Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedUserFunctionList(Expression<Func<SYS_B_USER, bool>> whereCondition);

        bool IsExistUser(string UserId, string password);

        Result SendPasswordMail(string UserId);

        IResult PermissionReset(string UserId);

        IResult PermissionReset(string UserId, string ip, string hostName);

        Result SendAlarmNotify(string UserId);

        Result ChangePassword(string UserId, string OldPassword, string NewPassword, string ConfirmPassword);

        bool UpdateErrorTimes(string userId);

        bool ClearErrorTimes(ClearLoginLockCommand command);
    }
}