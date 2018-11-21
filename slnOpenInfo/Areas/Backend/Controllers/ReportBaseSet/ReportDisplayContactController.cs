using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.ViewModel;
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
    public class ReportDisplayContactController : DetailBaseController<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT, ReportDisplayContact>
    {
        public override string AddNewForm
        {
            get
            {
                return "_ReportContactAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "ReportDisplayContact";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_ReportContactDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_ReportContactList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_ReportContactEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "表冊聯絡窗口設定";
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

        public ReportDisplayContactController()
            : this(new ReportDisplayContactService(), new ReportDisplayContact())
        {

        }
        public ReportDisplayContactController(ReportDisplayContactService service, ReportDisplayContact entity)
            : base(service, entity)
        {

        }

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