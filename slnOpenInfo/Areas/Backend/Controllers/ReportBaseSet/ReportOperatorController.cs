using IP_Web.DataAccess.IP;
using IP_Web.Service.ReportBase.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportOperatorController : DetailBaseController<ReportOperatorViewModel, SBR_REPORT_OPERATOR, IReportOperator>
    {
        private readonly ISysUserGroupService _sysUserGroupService;

        public ReportOperatorController(IReportOperatorService reportOperatorService, ISysUserGroupService sysUserGroupService) : base(reportOperatorService)
        {
            _sysUserGroupService = sysUserGroupService;
            FormModel.FormName = "表冊相關操作者設定";
            FormModel.ControllerName = "ReportOperator";
            FormModel.DisplayForm = "_ReportOperatorList";
            FormModel.FilterForm = "";
            FormModel.RptType = "";
        }

        public override string AddNewForm => "_ReportOperatorAddNew";

        public override string DeleteForm => "_ReportOperatorDelete";

        public override string EditForm => "_ReportOperatorEdit";

        public override bool IsDetialEditForm => true;

        public override string MasterControllerName => "ReportDisplay";

        public override string ReturnUrl => Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 });

        public override Result AfterConfirm(ReportOperatorViewModel obj, FormMode mode)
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
            FormModel.Entity = new ReportOperatorViewModel();
            if (!string.IsNullOrEmpty(Parameter.PrimaryKey))
                FormModel.Entity.REPORT_DISPLAY_KEY = Parameter.PrimaryKey;
            else
                FormModel.Entity.REPORT_DISPLAY_KEY = Parameter.MasterPrimaryKey;
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            ViewBag.UserGroup = new SelectList(_sysUserGroupService.Query(x => x.ACTIVE.Equals("Y")), "USER_GROUP_KEY", "USER_GROUP_NAME");

            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (RouteData.Values.ContainsKey("PrimaryKey"))
                ViewData["PrimaryKey"] = RouteData.Values["PrimaryKey"];
            else
            {
                if (Request.QueryString.AllKeys.Contains("PrimaryKey"))
                    ViewData["PrimaryKey"] = Request.QueryString["PrimaryKey"];
            }
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(ReportOperatorViewModel obj)
        {
            return obj.REPORT_DISPLAY_KEY;
        }

        public override Expression<Func<SBR_REPORT_OPERATOR, bool>> MasterFieldExpression(string value)
        {
            return x => x.REPORT_DISPLAY_KEY == value;
        }
    }
}