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
using System.Linq;
using System.Collections.Generic;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.Helper.PageParameter;
using Infrastructure.UI.Pagination;
using IP_Web.Service.System.PageParameter;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UserController : EditFormBaseController<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        private readonly IPasswordGenerator _passwordGenerator;
        private readonly ISysUserService _sysUserService;
        private readonly ISysUserGroupService _sysUserGroupService;
        private readonly ISysUserGroupMatchService _sysUserGroupMatchService;

        public override string BaseLayoutPage => "";

        public UserController(ISysUserService sysUserService
            , ISysSequenceService sysSeqService
            , ISysUserGroupService sysUserGroupService
            , ISysUserGroupMatchService sysUserGroupMatchService
            , IPasswordGenerator passwordGenerator) : base(sysUserService, sysSeqService)
        {
            _sysUserService = sysUserService;
            _passwordGenerator = passwordGenerator;
            _sysUserGroupService = sysUserGroupService;
            _sysUserGroupMatchService = sysUserGroupMatchService;
            FormModel.FormName = "使用者資料設定";
            FormModel.ControllerName = "User";
            FormModel.DisplayForm = "_UserList";
            FormModel.FilterForm = "_PartialUserFilter";
            FormModel.RptType = "";
            FormModel.AddNewForm = "UserAddNew";
            FormModel.EditForm = "_UserDelete";
            FormModel.DeleteForm = "_UserEdit";
        }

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

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            var userGroupList = _sysUserGroupService.GetAll().Select(x => new { x.USER_GROUP_KEY, x.USER_GROUP_NAME }).ToList();
            ViewBag.userGroupList = new SelectList(userGroupList.ToList(), "USER_GROUP_KEY", "USER_GROUP_NAME");
            var authorityList = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="是", Value="Y" },
                new SelectListItem {    Text ="否", Value="N" },
            }, "Value", "Text");
            ViewBag.authorityList = authorityList;

            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override IEnumerable<SysUserViewModel> FilterExecuting(string parameters)
        {
            UserParameterRequest Parameter = ParameterTranslate.Deserialize<UserParameterRequest>(parameters);
            IEnumerable<SysUserViewModel> userTable;
            IEnumerable<SysUserGroupMatchViewModel> userMatchTable;
            if (string.IsNullOrEmpty(Parameter.Authority))
                userTable = _sysUserService.GetAll();
            else
                userTable = _sysUserService.GetAll(x => x.ACTIVE == Parameter.Authority);
            if (Parameter.UserName != null && Parameter.UserName.Length > 0)
                userTable = userTable.Where(x => x.USER_NAME.Contains(Parameter.UserName));
            if (Parameter.UserGroupList == null || Parameter.UserGroupList.Length == 0)
                userMatchTable = _sysUserGroupMatchService.GetAll();
            else
                userMatchTable = _sysUserGroupMatchService.GetAll(x => parameters.Contains(x.USER_GROUP_KEY));
            return userTable
                .Join(userMatchTable
                , c => c.USER_KEY, s => s.USER_KEY, (c, s) => new SysUserViewModel
                {
                    RPT_SEQ = c.RPT_SEQ,
                    USER_KEY = c.USER_KEY,
                    USER_SERIAL_KEY = c.USER_SERIAL_KEY,
                    USER_ID = c.USER_ID,
                    USER_NAME = c.USER_NAME,
                    JOB_TITLE = c.JOB_TITLE,
                    ORGAN_ID = c.ORGAN_ID,
                    ORGAN_NAME = c.ORGAN_NAME,
                    E_MAIL = c.E_MAIL,
                    TELEPHONE = c.TELEPHONE,
                    EXTENSION = c.EXTENSION,
                    IP_ADR = c.IP_ADR,
                    MOBILE_PHONE = c.MOBILE_PHONE,
                    FIRST_TIME = c.FIRST_TIME,
                    ACTIVE = c.ACTIVE
                }).ToList();
        }

        [HttpPost]
        [AjaxValidateAntiForgeryTokenAttribute]
        public ActionResult PermissionReset(string UserId)
        {
            result = _sysUserService.PermissionReset(UserId) as Result;
            if (result != null || result.InnerResults.Count > 0)
            {
                result.Title = FormModel.FormName;
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
                return Json(new { success = false, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        [AjaxValidateAntiForgeryTokenAttribute]
        public ActionResult SendMail(string UserId)
        {
            result = _sysUserService.SendPasswordMail(UserId);
            if (result != null || result.InnerResults.Count > 0)
            {
                result.Title = FormModel.FormName;
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
                return Json(new { success = false, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        [AjaxValidateAntiForgeryTokenAttribute]
        public ActionResult SendAlarmNotify(string UserId)
        {
            result = _sysUserService.SendAlarmNotify(UserId);
            if (result != null || result.InnerResults.Count > 0)
            {
                result.Title = FormModel.FormName;
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
                return Json(new { success = false, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View(FormModel.DisplayForm, FormModel);
        }
    }
}