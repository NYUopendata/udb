using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.BaseModel;
using IP_Web.Service.ReportBase;
using IP_Web.Service.Base.BaseModel;
using C1MvcQueryCheck.Models;
using C1MvcQueryCheck.Models.DataRequest;

namespace C1MvcQueryCheck.Controllers.ReportGroup
{
    [Authorize]
    public class ReportDisplayController : EditBaseController<ReportDisplayViewModel, SBR_REPORT_DISPLAY, IReportDisplay>
    {
        public override string AddNewForm
        {
            get
            {
                return "ReportDisplayAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "ReportDisplay";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_ReportDisplayDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_ReportDisplayList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_ReportDisplayEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "表冊設定";
            }
        }

        public ReportDisplayController()
            : this(new ReportDisplayService())
        {

        }
        public ReportDisplayController(ReportDisplayService service)
            : base(service)
        {

        }
        public override Result AfterConfirm(ref ReportDisplayViewModel obj, FormMode mode)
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