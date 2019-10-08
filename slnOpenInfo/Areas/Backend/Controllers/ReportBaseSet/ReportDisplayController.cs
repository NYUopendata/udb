using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.ReportBase;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.Report.PageParameter;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportDisplayController : MasterBaseController<ReportDisplayViewModel, SBR_REPORT_DISPLAY, IReportDisplay>
    {
        private readonly IReportDisplayService _service;

        public override string AddNewForm => "ReportDisplayAddNew";
        public override string ControllerName => "ReportDisplay";

        public override string DeleteForm => "ReportDisplayDelete";

        public override string DisplayForm => "_ReportDisplayList";

        public override string EditForm => "ReportDisplayEdit";

        public override string FormName => "表冊設定";

        public override string FilterForm => "_ReportDisplayFilter";

        public override string RptType => throw new NotImplementedException();

        public override bool IsDetialEditForm => true;

        public ReportDisplayController(IReportDisplayService reportDisplayService)
            : base(reportDisplayService)
        {
            _service = reportDisplayService;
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
               .Select(x => new
               {
                   x.RPT_SEQ,
                   x.REPORT_GROUP_KEY,
                   GROUP_NAME = x.GROUP_TYPE + "-" + x.GROUP_NAME
               }).OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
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

        //[HttpPost]
        //public ActionResult Filter(string PrimaryKey)
        //{
        //    ReportDisplayParameters Parameter = new ReportDisplayParameters();
        //    Parameter.ReportName = PrimaryKey;
        //    FormModel.DataList = _service.Filter(Parameter).AsPagination(1, 10);
        //    FormModel.PageNumber = 1;
        //    FormModel.PageSize = 10;
        //    //var query = accountingWebService.Filter(Parameters);
        //    return PartialView(DisplayForm, FormModel);
        //}
    }
}