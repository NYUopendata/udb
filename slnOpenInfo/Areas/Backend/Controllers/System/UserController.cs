using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.DataAccess.IP;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.Helper.Password.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UserController : EditBaseController<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        private readonly IPasswordGenerator _passwordGenerator;
        private readonly ISysUserService _sysUserService;

        public UserController(ISysUserService sysUserService, IPasswordGenerator passwordGenerator) : base(sysUserService)
        {
            _sysUserService = sysUserService;
            _passwordGenerator = passwordGenerator;
            FormModel.FormName = "使用者資料設定";
            FormModel.ControllerName = "User";
            FormModel.DisplayForm = "_UserList";
            FormModel.FilterForm = "";
            FormModel.RptType = "";
        }

        public override string AddNewForm => "UserAddNew";
        public override string DeleteForm => "_UserDelete";
        public override string EditForm => "_UserEdit";

        public override Result AfterConfirm(SysUserViewModel obj, FormMode mode)
        {
            if (obj == null)
                throw new ArgumentException("after confirm viewModel is null");
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
                    obj.PASSWORD = _passwordGenerator.AutoCreatePassword();
                    break;
                case FormMode.Modify:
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

        [HttpPost]
        public ActionResult PermissionReset(string UserId)
        {
            result = _sysUserService.PermissionReset(UserId) as Result;
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = $"{DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View("_UserList", FormModel);
        }

        public ActionResult SendMail(string UserId)
        {
            result = _sysUserService.SendPasswordMail(UserId);
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = $"{DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View("_UserList", FormModel);
        }

        public ActionResult SendAlarmNotify(string UserId)
        {
            result = _sysUserService.SendAlarmNotify(UserId);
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