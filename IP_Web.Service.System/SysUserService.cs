using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Domain.Common.Email;
using IP_Web.Domain.Common.Email.Interface;
using IP_Web.Domain.Common.Email.Template;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Infrastructure.Helper.Password.Interface;
using Infrastructure.Helper.Password;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using IP_Web.Service.System.Commands;
using IP_Web.Domain.Entities.Users;

namespace IP_Web.Service.System
{
    public class SysUserService : ServiceBase<SysUserViewModel, SYS_B_USER, SysUser, SYS_B_USER_LOG>, ISysUserService
    {
        public SysUserService()
            : this(new SysUser(), new SysUserLog())
        {
            ResultList = new Result();
        }

        public SysUserService(SysUser user, SysUserLog userlog)
            : base(user, userlog)
        {
            ResultList = new Result();
        }

        private IPasswordGenerator _passwordGenerator => new PasswordGenerator();

        private List<SysUserAuthorizedFunctionViewModel> _FilterResult;

        private Result ResultList;

        public override IResult Validation(SysUserViewModel entity)
        {
            Result result = new Result
            {
                Success = true
            };
            return result;
        }

        public async Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedUserFunctionList(Expression<Func<SYS_B_USER, bool>> whereCondition)
        {
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var userData = await (from tblUser in db.SYS_B_USER.Where(whereCondition).Where(x => x.ACTIVE.Equals("Y"))
                                      .Select(x => new { x.USER_KEY, x.USER_ID, x.USER_NAME, x.JOB_TITLE, x.E_MAIL, x.PASSWORD, x.IP_ADR })
                                      join tblUserGroupMatchTable in db.SYS_B_USER_GROUP_MATCH.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.USER_GROUP_KEY, x.USER_KEY })
                                      on tblUser.USER_KEY equals tblUserGroupMatchTable.USER_KEY
                                      join tblUserGroupTable in db.SYS_B_USER_GROUP.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.USER_GROUP_KEY, x.USER_GROUP_ID, x.USER_GROUP_NAME })
                                      on tblUserGroupMatchTable.USER_GROUP_KEY equals tblUserGroupTable.USER_GROUP_KEY
                                      join tblUserGroupFunctionTable in db.SYS_B_USER_GROUP_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.USER_GROUP_KEY, x.FUNCTION_KEY })
                                      on tblUserGroupTable.USER_GROUP_KEY equals tblUserGroupFunctionTable.USER_GROUP_KEY
                                      join tblFunctionTable in db.SYS_B_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x => new { x.FUNCTION_KEY, x.FUNCTION_ID, x.FUNCTION_NAME, x.ROOT_TYPE, x.FATHER_FUNCTION_KEY, x.SUB_ITEM, x.CONTROLLER, x.ACTION, x.SEQUENCE })
                                      on tblUserGroupFunctionTable.FUNCTION_KEY equals tblFunctionTable.FUNCTION_KEY
                                      select new SysUserAuthorizedFunctionViewModel
                                      {
                                          USER_KEY = tblUser.USER_KEY,
                                          USER_ID = tblUser.USER_ID,
                                          USER_NAME = tblUser.USER_NAME,
                                          JOB_TITLE = tblUser.JOB_TITLE,
                                          E_MAIL = tblUser.E_MAIL,
                                          PASSWORD = tblUser.PASSWORD,
                                          IP_ADR = tblUser.IP_ADR,
                                          USER_GROUP_KEY = tblUserGroupTable.USER_GROUP_KEY,
                                          USER_GROUP_ID = tblUserGroupTable.USER_GROUP_ID,
                                          USER_GROUP_NAME = tblUserGroupTable.USER_GROUP_NAME,
                                          FUNCTION_KEY = tblFunctionTable.FUNCTION_KEY,
                                          FUNCTION_ID = tblFunctionTable.FUNCTION_ID,
                                          FUNCTION_NAME = tblFunctionTable.FUNCTION_NAME,
                                          ROOT_TYPE = tblFunctionTable.ROOT_TYPE,
                                          FATHER_FUNCTION_KEY = tblFunctionTable.FATHER_FUNCTION_KEY,
                                          SUB_ITEM = tblFunctionTable.SUB_ITEM,
                                          CONTROLLER = tblFunctionTable.CONTROLLER,
                                          ACTION = tblFunctionTable.ACTION,
                                          SEQUENCE = tblFunctionTable.SEQUENCE
                                      }).AsNoTracking().ToListAsync();
                _FilterResult = userData;
            }
            return _FilterResult;
        }

        public string GetUserGroupUniversity(string userKey)
        {
            string universityKey = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from tblUser in db.SYS_B_USER.Where(x => x.USER_KEY.Equals(userKey))
                             join tbluniversityMtl in db.SBRD_UNIVERSITY_MTL on tblUser.ORGAN_ID equals tbluniversityMtl.STAT_UNIVERSITY_ID
                             where tblUser.ACTIVE.Equals("Y")
                             select new { tbluniversityMtl.UNIVERSITY_KEY }).AsNoTracking().FirstOrDefault();
                if (query != null)
                    universityKey = query.UNIVERSITY_KEY;
            }
            return universityKey;
        }

        public bool IsUniversity(string userKey)
        {
            if (string.IsNullOrEmpty(GetUserGroupUniversity(userKey)))
                return false;
            else
                return true;
        }

        public Result SendPasswordMail(string UserId)
        {
            string NewPassword = _passwordGenerator.AutoCreatePassword();
            if (IsResetPassWordSuccess(UserId, NewPassword))
            {
                ResultList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Success, Messages = "重設密碼成功" });
                INotificationService notificationService = new EmailService(CreateEmailContactInfo(UserId, NewPassword));
                ResultList.InnerResults.AddRange(notificationService.Send().InnerResults);
            }
            else
                ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "重設密碼失敗" });
            return ResultList;
        }

        private AccountNotify CreateEmailContactInfo(string UserId, string NewPassWord)
        {
            SysUserViewModel objUser = base.GetSingle(x => x.USER_ID.Equals(UserId));
            AccountNotify PasswordNotify = new AccountNotify(
            new ContactInfo
            {
                JobTitle = objUser.JOB_TITLE,
                Name = objUser.USER_NAME,
                Subject = "大專校院校務資訊公開帳號通知",
                Account = objUser.USER_ID,
                PassWord = NewPassWord,
                Email = objUser.E_MAIL.Trim(),
            });
            if (string.IsNullOrEmpty(PasswordNotify.From))
                PasswordNotify.From = "opendata@yuntech.edu.tw";
            PasswordNotify.ExpirationDate = "113年12月16日至113年12月23日下午17時";
            return PasswordNotify;
        }

        public Result ChangePassword(string UserId, string OldPassword, string NewPassword, string ConfirmPassword)
        {
            if (IsPassWordFormatCrroect(OldPassword, NewPassword, ConfirmPassword))
            {
                if (IsExistUser(UserId, OldPassword))
                {
                    if (IsResetPassWordSuccess(UserId, ConfirmPassword))
                    {
                        ResultList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Success, Messages = "密碼修改成功，下次登入後請使用新密碼" });
                    }
                }
                else
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "舊密碼錯誤，請重新確認" });
            }
            return ResultList;
        }

        private bool IsPassWordFormatCrroect(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            if (string.IsNullOrEmpty(OldPassword))
                ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入舊密碼" });
            if (string.IsNullOrEmpty(NewPassword))
                ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入新密碼" });
            else
            {
                //Regex regex = new Regex(@"^(?=.*\d)(?=.*[a-zA-Z])(?=.*\W).{8,30}$");
                Regex regex = new Regex(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,30}$");
                if (!regex.IsMatch(NewPassword))
                {
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個數字" });
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個大寫或小寫英文字母" });
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個特殊符號" });
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "字串長度在 8 ~30 個字母之間" });
                }
            }
            if (string.IsNullOrEmpty(ConfirmPassword))
                ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入確認新密碼" });
            if (!string.IsNullOrEmpty(NewPassword) && string.IsNullOrEmpty(ConfirmPassword))
            {
                if (!NewPassword.Equals(ConfirmPassword))
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "確認新密碼輸入不正確，請重新確認" });
                if (OldPassword.Equals(NewPassword))
                    ResultList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "舊密碼與新密碼相同，請重新確認" });
            }
            return ResultList.InnerResults.Where(x => x.Success.Equals(false)).Count() == 0;
        }

        public bool IsExistUser(string UserId, string password)
        {
            var user = base.GetAll().FirstOrDefault(x => x.USER_ID.Equals(UserId) && x.ACTIVE == "Y");
            var isPasswordCorrect = false;
            if (user != null)
            {
                // Verify the input password against the stored password hash
                isPasswordCorrect = _passwordGenerator.VerifyPassword(password, user.PASSWORD, HashType.PBKDF2);
                if (!isPasswordCorrect)
                    UpdateErrorTimes(UserId);
            }
            else
            {
                // Perform a dummy password check for timing attack mitigation
                var dummyHashed = _passwordGenerator.HashPassword("dummy", HashType.PBKDF2);
                _passwordGenerator.VerifyPassword(password, dummyHashed, HashType.PBKDF2);
            }
            return isPasswordCorrect;
        }

        private bool IsResetPassWordSuccess(string UserId, string PassWord)
        {
            SysUserViewModel objUser = base.GetSingle(x => x.USER_ID.Equals(UserId));
            objUser.USER_SERIAL_KEY++;
            objUser.PASSWORD = _passwordGenerator.HashPassword(PassWord, HashType.PBKDF2);
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            var ip = HttpContext.Current == null ? "127.0.0.1" : HttpContext.Current.Request.UserHostAddress;
            objUser.LOCAL_HOST_IP = ip;
            var hostName = HttpContext.Current == null ? "auto" : HttpContext.Current.Request.Url.Host;
            objUser.LOCAL_HOST_NAME = hostName;
            objUser.ERROR_TIMES = 0;
            objUser.ACTIVE = "Y";
            return base.Update(objUser).Success;
        }

        public Result SendAlarmNotify(string UserId)
        {
            Result InfoList = new Result();
            SysUserViewModel User = GetSingle(x => x.USER_ID.Equals(UserId));
            OpenDataAlarmNotify AlarmNotify = new OpenDataAlarmNotify(new ContactInfo
            {
                JobTitle = User.JOB_TITLE,
                Name = User.USER_NAME,
                Subject = EmailErrorMessage.Title,
                Account = User.USER_ID,
                Email = User.E_MAIL
            })
            {
                CC = "opendata@yuntech.edu.tw",
            };
            INotificationService notificationService = new EmailService(AlarmNotify);
            InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            return InfoList;
        }

        public IResult PermissionReset(string UserId)
        {
            Result InfoList = new Result();
            SysUserViewModel objUser = GetSingle(x => x.USER_ID.Equals(UserId));
            objUser.USER_SERIAL_KEY = objUser.USER_SERIAL_KEY + 1;
            if (objUser.ACTIVE == "Y")
                objUser.ACTIVE = "N";
            else
                objUser.ACTIVE = "Y";
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            objUser.LOCAL_HOST_IP = HttpContext.Current.Request.UserHostAddress;
            objUser.LOCAL_HOST_NAME = HttpContext.Current.Request.Url.Host;
            return base.Update(objUser);
        }

        public IResult PermissionReset(string UserId, string ip, string hostName)
        {
            Result InfoList = new Result();
            SysUserViewModel objUser = GetSingle(x => x.USER_ID.Equals(UserId));
            objUser.USER_SERIAL_KEY = objUser.USER_SERIAL_KEY + 1;
            if (objUser.ACTIVE == "Y")
                objUser.ACTIVE = "N";
            else
                objUser.ACTIVE = "Y";
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            objUser.LOCAL_HOST_IP = ip;
            objUser.LOCAL_HOST_NAME = hostName;
            return base.Update(objUser);
        }

        public bool UpdateErrorTimes(string userId)
        {
            SysUserViewModel objUser = base.GetSingle(x => x.USER_ID == userId && x.ACTIVE == "Y");
            if (objUser.ERROR_TIMES < 3)
            {
                objUser.ERROR_TIMES++;
            }
            if (objUser.ERROR_TIMES == 3)
            {
                objUser.ACTIVE = "N";
            }
            objUser.USER_SERIAL_KEY++;
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            objUser.LOCAL_HOST_IP = HttpContext.Current.Request.UserHostAddress;
            objUser.LOCAL_HOST_NAME = HttpContext.Current.Request.Url.Host;
            return base.Update(objUser).Success;
        }

        public bool ClearErrorTimes(ClearLoginLockCommand command)
        {
            SysUserViewModel objUser = base.GetSingle(x => x.USER_ID == command.UserId && x.ACTIVE == "Y");
            objUser.ERROR_TIMES = 0;
            objUser.USER_SERIAL_KEY++;
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            objUser.LOCAL_HOST_IP = command.IP;
            objUser.LOCAL_HOST_NAME = command.HostName;
            return base.Update(objUser).Success;
        }
    }
}