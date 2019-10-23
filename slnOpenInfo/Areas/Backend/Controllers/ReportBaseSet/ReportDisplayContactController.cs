using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.Interface;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportDisplayContactController : DetailBaseController<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT, IReportDisplayContact>
    {
        public ReportDisplayContactController(IReportDisplayContactService reportDisplayContactService) : base(reportDisplayContactService)
        {
            this.FormName = "表冊聯絡窗口設定";
            this.ControllerName = "ReportDisplayContact";
            this.DisplayForm = "_ReportContactList";
            this.FilterForm = "";
            this.RptType = "";
        }

        public override string AddNewForm => "_ReportContactAddNew";

        public override string DeleteForm => "_ReportContactDelete";

        public override string EditForm => "_ReportContactEdit";

        public override bool IsDetialEditForm => true;

        public override string MasterControllerName => "ReportDisplay";

        public override string ReturnUrl => Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 });

        public override Result AfterConfirm(ReportDisplayContactViewModel obj, FormMode mode)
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
            FormModel.Entity = new ReportDisplayContactViewModel();
            FormModel.Entity.REPORT_DISPLAY_KEY = Parameter.MasterPrimaryKey;
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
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

        public override string GetMasterKey(ReportDisplayContactViewModel obj)
        {
            return obj.REPORT_DISPLAY_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_CONTACT, bool>> MasterFieldExpression(string value)
        {
            return x => x.REPORT_DISPLAY_KEY == value;
        }
    }
}