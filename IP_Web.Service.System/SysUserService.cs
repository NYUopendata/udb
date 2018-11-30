using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Extension;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Interface;
using IP_Web.Service.Common.Email.Template;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.System
{
    public class SysUserService : ServiceBase<SysUserViewModel, SYS_B_USER, SysUser, SYS_B_USER_LOG>, ISysUserService
    {
        private SHA256 sha256;

        public SysUserService()
            : this(new SysUser(), new SysUserLog())
        {
            sha256 = new SHA256CryptoServiceProvider();
        }

        public SysUserService(SysUser user, SysUserLog userlog)
            : base(user, userlog)
        { }

        private List<SysUserAuthorizedFunctionViewModel> _resultList;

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
                _resultList = userData;
            }
            return _resultList;
        }

        public string GetUserGroupUniversity(string userKey)
        {
            string universityKey = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from tblUser in db.SYS_B_USER.Where(x => x.USER_KEY.Equals(userKey))
                             join tbluniversityMtl in db.SBRD_UNIVERSITY_MTL on tblUser.ORGAN_ID equals tbluniversityMtl.STAT_UNIVERSITY_ID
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

        public Result SendMail(string UserKey)
        {
            Result InfoList = new Result();
            SysUserViewModel objUser = base.GetSingle(UserKey);
            ContactInfo view = new ContactInfo
            {
                JobTitle = objUser.JOB_TITLE,
                Name = objUser.USER_NAME,
                Subject = "大專校院校務資訊公開帳號通知",
                Account = objUser.USER_ID
            };
            string NewPassword = ResetPassword(UserKey);
            if (string.IsNullOrEmpty(NewPassword))
            {
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "重設密碼失敗" });
                return InfoList;
            }
            else
            {
                InfoList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Success, Messages = "重設密碼成功" });
                view.PassWord = NewPassword;
            }

            view.Email = objUser.E_MAIL;
            INotificationService notificationService = new EmailService(new AccountNotify(view));
            InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            return InfoList;
        }

        public Result ChangePassword(string UserId, string OldPassword, string NewPassword, string ConfirmPassWord)
        {
            Result InfoList = new Result();
            if (string.IsNullOrEmpty(OldPassword))
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入舊密碼" });
            if (string.IsNullOrEmpty(NewPassword))
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入新密碼" });
            else
            {
                //Regex regex = new Regex(@"^(?=.*\d)(?=.*[a-zA-Z])(?=.*\W).{8,30}$");
                Regex regex = new Regex(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,30}$");
                if (!regex.IsMatch(NewPassword))
                {
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個數字" });
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個大寫或小寫英文字母" });
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "至少有一個特殊符號" });
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "字串長度在 8 ~30 個字母之間" });
                }
            }
            if (string.IsNullOrEmpty(ConfirmPassWord))
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "請輸入確認新密碼" });
            if (!string.IsNullOrEmpty(NewPassword) && string.IsNullOrEmpty(ConfirmPassWord))
            {
                if (!NewPassword.Equals(ConfirmPassWord))
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "確認新密碼輸入不正確，請重新確認" });
                if (OldPassword.Equals(NewPassword))
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "舊密碼與新密碼相同，請重新確認" });
            }
            if (InfoList.InnerResults.Any(x => x.Success.Equals(false)))
            {
                InfoList.Success = false;
                return InfoList;
            }
            SysUserViewModel objUser = base.GetSingle(x => x.USER_ID.Equals(UserId));
            if (objUser is null)
            {
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "此帳號不存在，請重新確認" });
                return InfoList;
            }
            string oldPassWord = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(OldPassword)));
            if (!objUser.PWD.Equals(oldPassWord))
            {
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "舊密碼輸入錯誤，請重新確認" });
                return InfoList;
            }
            objUser.USER_SERIAL_KEY += 1;
            objUser.PWD = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(ConfirmPassWord)));
            objUser.TRX_DATE = IPEntities.GetSysDateTime();
            objUser.LOCAL_HOST_IP = HttpContext.Current.Request.UserHostAddress;
            objUser.LOCAL_HOST_NAME = HttpContext.Current.Request.Url.Host;
            if (Update(objUser).Success)
                InfoList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Success, Messages = "密碼修改成功，下次登入後請使用新密碼" });
            return InfoList;
        }

        public string ResetPassword(string UserKey)
        {
            SysUserViewModel objUser = base.GetSingle(UserKey);
            RandomPassword password = new RandomPassword();
            string NewPassword = password.GetRandomPassword(8);
            objUser.PASSWORD = NewPassword;
            string Sha256NewPassword = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(NewPassword)));
            objUser.USER_SERIAL_KEY = +1;
            objUser.PWD = Sha256NewPassword;
            if (base.Update(objUser).Success || !base.Update(objUser).InnerResults.Any(x => x.Success.Equals(false)))
                return NewPassword;
            else
                return string.Empty;
        }

        public string FindUser(string UserId, string Password)
        {
            string ShaPassword = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(Password)));
            SysUserViewModel TargetIUser = GetSingle(x => x.USER_ID.Equals(UserId) && x.PASSWORD.Equals(Password));
            if (TargetIUser != null)
                return TargetIUser.USER_KEY;
            else
                return string.Empty;
        }
    }
}