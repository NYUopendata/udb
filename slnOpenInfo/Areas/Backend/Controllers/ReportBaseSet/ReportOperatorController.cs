using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.ViewModel;
using IP_Web.Service.System;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportOperatorController : DetailBaseController<ReportOperatorViewModel, SBR_REPORT_OPERATOR, ReportOperator>
    {
        public override string AddNewForm
        {
            get
            {
                return "_ReportOperatorAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "ReportOperator";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_ReportOperatorDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_ReportOperatorList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_ReportOperatorEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "表冊相關操作者設定";
            }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
            }
        }

        public override string MasterControllerName
        {
            get
            {
                return "ReportDisplay";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 });

        public ReportOperatorController()
            : this(new ReportOperatorService(), new ReportOperator())
        {

        }
        public ReportOperatorController(ReportOperatorService service, ReportOperator entity)
            : base(service, entity)
        {

        }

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
            if(!string.IsNullOrEmpty(Parameter.PrimaryKey))
                FormModel.Entity.REPORT_DISPLAY_KEY = Parameter.PrimaryKey;
            else
                FormModel.Entity.REPORT_DISPLAY_KEY = Parameter.MasterPrimaryKey;
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            SysUserGroupService UserGroup = new SysUserGroupService();
            ViewBag.UserGroup = new SelectList(UserGroup.Query(x => x.ACTIVE.Equals("Y")), "USER_GROUP_KEY", "USER_GROUP_NAME");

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