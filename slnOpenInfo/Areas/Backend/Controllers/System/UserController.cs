using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System;
using IP_Web.DataAccess.IP;
using IP_Web.Extension;
using IP_Web.Service.Base.BaseModel;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase;
using System.Security.Cryptography;
using System.Text;
using IP_Web.Service.System.Interface;
using IP_Web.Extension.Password.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UserController : EditBaseController<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        public UserController()
            : this(new SysUserService())
        {
        }

        public UserController(SysUserService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "UserAddNew"; }
        }

        public override string ControllerName
        {
            get { return "User"; }
        }

        public override string DeleteForm
        {
            get { return "_UserDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_UserList"; }
        }

        public override string EditForm
        {
            get { return "_UserEdit"; }
        }

        public override string FormName
        {
            get { return "使用者資料設定"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        private IPasswordGenerator password => new PasswordGenerator();

        public override Result AfterConfirm(SysUserViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
                    obj.PASSWORD = password.AutoCreatePassword();
                    break;

                case FormMode.Modify:
                    obj.PASSWORD = password.EncryptPassWordSha256(obj.PWD);
                    break;
            }

            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public ActionResult SendMail(string UserId)
        {
            ISysUserService User = Service as ISysUserService;
            result = User.SendPasswordMail(UserId);
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = string.Format("{0}{1}", DisplayForm, "replacetarget"), messageUrl });
            }
            return View("_UserList", FormModel);
        }

        public ActionResult SendAlarmNotify(string UserId)
        {
            ISysUserService User = Service as ISysUserService;
            result = User.SendAlarmNotify(UserId);
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = string.Format("{0}{1}", DisplayForm, "replacetarget"), messageUrl });
            }
            return View("_UserList", FormModel);
        }
    }
}