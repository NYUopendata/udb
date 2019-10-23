using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UserGroupController : MasterBaseController<SysUserGroupViewModel, SYS_B_USER_GROUP, ISysUserGroup>
    {
        // GET: UserGroup
        public UserGroupController(ISysUserGroupService sysUserGroupService)
            : base(sysUserGroupService)
        {
            this.FormName = "使用者群組設定";
            this.ControllerName = "UserGroup";
            this.DisplayForm = "_UserGroupList";
            this.FilterForm = string.Empty;
            this.RptType = string.Empty;
        }

        public override string AddNewForm => "UserGroupAddNew";

        public override string DeleteForm => "UserGroupDelete";

        public override string EditForm => "UserGroupEdit";

        public override bool IsDetialEditForm => false;

        public override Result AfterConfirm(SysUserGroupViewModel obj, FormMode mode)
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
    }
}