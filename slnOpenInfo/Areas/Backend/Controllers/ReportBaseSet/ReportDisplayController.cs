using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.Service.ReportBase.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.MemoryCache;
using System.Collections.Generic;
using Infrastructure.Helper.Result.Interface;
using IP_Web.Domain.Common;
using IP_Web.Service.System.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.Report.PageParameter;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportDisplayController : MasterFormBaseController<ReportDisplayViewModel, SBR_REPORT_DISPLAY, IReportDisplay>
    {
        private readonly IReportDisplayService _service;
        private readonly IReportGroupService _reportGroup;
        public override bool IsDetialEditForm => true;

        public override string BaseLayoutPage => "";

        public override bool UsePartialEditPage => false;

        public override bool UsePartialDeletePage => false;

        public ReportDisplayController(IReportDisplayService reportDisplayService, IReportGroupService reportGroup, ISysSequenceService sysSeqService)
        : base(reportDisplayService, sysSeqService)
        {
            _service = reportDisplayService;
            _reportGroup = reportGroup;
            FormModel.FormName = "表冊設定";
            FormModel.ControllerName = "ReportDisplay";
            FormModel.DisplayForm = "_ReportDisplayList";
            FormModel.FilterForm = "_ReportDisplayFilter";
            FormModel.RptType = "ReportDisplay";
            FormModel.AddNewForm = "ReportDisplayAddNew";
            FormModel.EditForm = "ReportDisplayEdit";
            FormModel.DeleteForm = "ReportDisplayDelete";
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

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///

            var reportGroupList = _reportGroup.GetAll(x => x.ACTIVE == "Y").Select(x => new { x.REPORT_GROUP_KEY, Name=$"{x.GROUP_TYPE}-{x.GROUP_NAME}" });
            reportGroupList.ToList().Insert(0, new { REPORT_GROUP_KEY = "請選擇", Name = "" });
            ViewBag.ReportGroupList = new SelectList(reportGroupList, "REPORT_GROUP_KEY", "Name");

            var collectPeriod = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="3月", Value="3" },
                new SelectListItem {    Text ="10月", Value="10" },
            }, "Value", "Text");
            ViewBag.CollectPeriodList = collectPeriod;

            var status = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="使用中", Value="Current" },
                new SelectListItem {    Text ="測試", Value="Test" },
                new SelectListItem {    Text ="暫存", Value="Temp" }
            }, "Value", "Text");
            ViewBag.StatusList = status;


            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public ActionResult RemoveCache(FormDataRequest Parameter)
        {
            string reportId = _service.GetSingle(Parameter.PrimaryKey).REPORT_ID;
            MemoryCache.Cache.Remove(reportId);
            return RedirectToAction("Index", Parameter.PageNumber);
        }

        [HttpPost]
        public ActionResult ClearCache()
        {
            MemoryCache.Cache.ClearAll();
            result = new Result();
            result.Success = true;
            result.Title = FormModel.FormName;
            result.InnerResults.Add(new Result { Success = true, Messages = "已清除全部快取" });
            TempData["Restult"] = result;
            string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
            return Json(new { success = false, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
        }

        public override IEnumerable<ReportDisplayViewModel> FilterExecuting(string Parameter)
        {
            ReportDisplayParameters parameters = ParameterTranslate.Deserialize<ReportDisplayParameters>(Parameter);
            IEnumerable < ReportDisplayViewModel > dataList= _service.GetAll();
            if (!string.IsNullOrEmpty(parameters.ReportGroup))
                dataList=dataList.Where(x => x.REPORT_GROUP_KEY == parameters.ReportGroup);
            if (!string.IsNullOrEmpty(parameters.CollectPeriod))
                dataList=dataList.Where(x => x.COLLECTION_TIME.Contains(parameters.CollectPeriod));
            if (!string.IsNullOrEmpty(parameters.Status))
                dataList=dataList.Where(x => x.DISPLAY_ON_OPENDATA == parameters.Status);
            return dataList;
        }
    }
}