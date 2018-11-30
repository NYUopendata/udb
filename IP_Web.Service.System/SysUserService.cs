using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using IP_Web.Service.Common.Email.Interface;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Template;
using IP_Web.Extension;
using System.Security.Cryptography;

namespace IP_Web.Service.System
{
    public class SysUserService : ServiceBase<SysUserViewModel, SYS_B_USER, SysUser,SYS_B_USER_LOG>, ISysUserService
    {
        public SysUserService()
            : this(new SysUser(), new SysUserLog())
        {

        }
        public SysUserService(SysUser user, SysUserLog userlog)
            : base(user, userlog)
        { }

        private List<SysUserAuthorizedFunctionViewModel> _resultList;
     
        public async Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedUserFunctionList(Expression<Func<SYS_B_USER, bool>> whereCondition)
        {
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var userData = await (from tblUser in db.SYS_B_USER.Where(whereCondition).Where(x=>x.ACTIVE.Equals("Y"))
                                      .Select(x=>new { x.USER_KEY,x.USER_ID,x.USER_NAME,x.JOB_TITLE,x.E_MAIL,x.PASSWORD,x.IP_ADR})
                                      join tblUserGroupMatchTable in db.SYS_B_USER_GROUP_MATCH.Where(x=>x.ACTIVE.Equals("Y")).Select(x=>new { x.USER_GROUP_KEY,x.USER_KEY})
                                      on tblUser.USER_KEY equals tblUserGroupMatchTable.USER_KEY
                                      join tblUserGroupTable in db.SYS_B_USER_GROUP.Where(x => x.ACTIVE.Equals("Y")).Select(x=>new { x.USER_GROUP_KEY,x.USER_GROUP_ID,x.USER_GROUP_NAME})
                                      on tblUserGroupMatchTable.USER_GROUP_KEY equals tblUserGroupTable.USER_GROUP_KEY
                                      join tblUserGroupFunctionTable in db.SYS_B_USER_GROUP_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x=>new { x.USER_GROUP_KEY,x.FUNCTION_KEY})
                                      on tblUserGroupTable.USER_GROUP_KEY equals tblUserGroupFunctionTable.USER_GROUP_KEY
                                      join tblFunctionTable in db.SYS_B_FUNCTION.Where(x => x.ACTIVE.Equals("Y")).Select(x => new {x.FUNCTION_KEY,x.FUNCTION_ID,x.FUNCTION_NAME,x.ROOT_TYPE,x.FATHER_FUNCTION_KEY,x.SUB_ITEM,x.CONTROLLER,x.ACTION,x.SEQUENCE })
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

        public override IResult Validation(SysUserViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

        public Result SendMail(string UserKey)
        {
            Result InfoList = new Result();
            SysUserViewModel objUser = base.GetSingle(UserKey);
            ContactInfo view = new ContactInfo();
            view.JobTitle = objUser.JOB_TITLE;
            view.Name = objUser.USER_NAME;
            view.Subject = "大專校院校務資訊公開帳號通知";
            view.Account = objUser.USER_ID;
            string NewPassword= ResetPassword(UserKey);
            if (string.IsNullOrEmpty(NewPassword))
            {
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Danger, Messages = "重設密碼失敗" });
                return InfoList;
            }
            else
            {
                InfoList.InnerResults.Add(new Result { Success = true,Level=ResultLevel.Success, Messages = "重設密碼成功" });
                view.PassWord = NewPassword;
            }

            view.Email = objUser.E_MAIL;
            INotificationService notificationService = new EmailService(new AccountNotify(view));
            InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            return InfoList;
        }

        private string ResetPassword(string UserKey)
        {
            SysUserViewModel objUser = base.GetSingle(UserKey);
            RandomPassword password = new RandomPassword();
            string NewPassword= password.GetRandomPassword(8);
            objUser.PASSWORD = NewPassword;
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            string Sha256NewPassword = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(NewPassword)));
            objUser.USER_SERIAL_KEY = +1;
            objUser.PWD = Sha256NewPassword;
            if (base.Update(objUser).Success || !base.Update(objUser).InnerResults.Any(x => x.Success.Equals(false)))
                return NewPassword;
            else
                return string.Empty ;
        }
    }
}
