using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.ReportBase;
using IP_Web.Service.Base.BaseModel;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportDisplayController : MasterBaseController<ReportDisplayViewModel, SBR_REPORT_DISPLAY, IReportDisplay>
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
                return "ReportDisplayDelete";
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
                return "ReportDisplayEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "表冊設定";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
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
        public override Result AfterConfirm(ReportDisplayViewModel obj, FormMode mode)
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
            var ReportGroup = ContextManager.GetObjectSet(new SBR_REPORT_GROUP(), ContextManager.DataAccessIP)
                .Where(x => x.ACTIVE.Equals("Y"))
               .Select(x => new { RPT_SEQ = x.RPT_SEQ
               , REPORT_GROUP_KEY = x.REPORT_GROUP_KEY
               , GROUP_NAME = x.GROUP_TYPE+"-"+x.GROUP_NAME })
               .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ReportGroup = new SelectList(ReportGroup, "REPORT_GROUP_KEY", "GROUP_NAME");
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