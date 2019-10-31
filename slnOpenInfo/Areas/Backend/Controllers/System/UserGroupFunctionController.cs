using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UserGroupFunctionController : EditBaseController<SysUserGroupFunctionViewModel, SYS_B_USER_GROUP_FUNCTION, ISysUserGroupFuction>
    {
        public UserGroupFunctionController(ISysUserGroupFunctionService sysUserGroupFunctionService)
            : base(sysUserGroupFunctionService)
        {
            FormModel.FormName = "群組權限功能設定";
            FormModel.ControllerName = "UserGroupFunction";
            FormModel.DisplayForm = "_UserGroupFunctionList";
            FormModel.FilterForm = "";
            FormModel.RptType = "";
        }

        public override string AddNewForm => "UserGroupFunctionAddNew";

        public override string DeleteForm => "_UserGroupFunctionDelete";

        public override string EditForm => "_UserGroupFunctionEdit";

        public override Result AfterConfirm(SysUserGroupFunctionViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            var functionTable = ContextManager.GetObjectSet(new SYS_B_FUNCTION(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            ViewBag.FunctionList = new SelectList(functionTable, "FUNCTION_KEY", "FUNCTION_NAME");
            ViewBag.UserGroupList = new SelectList(userGroupTable, "USER_GROUP_KEY", "USER_GROUP_NAME");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        // GET: UserFunctionGroup
    }
}