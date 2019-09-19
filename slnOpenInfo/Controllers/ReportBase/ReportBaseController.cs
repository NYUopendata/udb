using GemBox.Spreadsheet;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.ActionFilter;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase.FormModel;
using IP_Web.ReportBase.Interface;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.System.ViewModel;
using Newtonsoft.Json;
using OpenData.ActionFilter;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CustomResult;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;

namespace OpenData.Controllers.ReportBase
{
    public abstract class ReportBaseController<TViewModel> : Controller, IBaseController<TViewModel>, IReportFormAction<TViewModel>, IFilterFormInfo
            where TViewModel : class
    {
        /// <summary>
        /// 控制器名稱
        /// </summary>
        public abstract string ControllerName { get; }

        /// <summary>
        /// 顯示頁面
        /// </summary>
        public abstract string DisplayForm { get; }

        /// <summary>
        /// 查詢條件介面
        /// </summary>
        public abstract string FilterForm { get; }

        /// <summary>
        /// 統計卡片
        /// </summary>
        public abstract string CardForm { get; }

        /// <summary>
        /// 表冊種類
        /// </summary>
        public abstract string RptType { get; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        public string FormName => ReportExport.ExportSheetFormName;

        /// <summary>
        /// 匯出檔案表頭
        /// </summary>
        public string[] SheetHeader => ReportExport.ExportSheetHeader(FormName);

        /// <summary>
        /// 匯出檔案欄位
        /// </summary>
        public string[] SheetColumn => ReportExport.ExportSheetColumn(User.Identity.IsAuthenticated);

        /// <summary>
        /// 頁面Model
        /// </summary>
        public FormModel<TViewModel> FormModel { get; set; }

        public IReadOnlyAppService<TViewModel> ReadOnlyAppReportService;
        protected IReportExport ReportExport;
        protected IStatCardAppService<TViewModel> _statCardAppService;

        /// <summary>
        /// 執行結果
        /// </summary>
        protected Result result;

        protected int DefaultPageNumber = 1;

        protected int DefaultPageSize = 10;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public ReportBaseController(IReadOnlyAppService<TViewModel> _ReadOnlyAppReportService)
        {
            ReadOnlyAppReportService = _ReadOnlyAppReportService;
            ReportExport = _ReadOnlyAppReportService as IReportExport;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
            FormModel.ControllerName = ControllerName;
            FormModel.DisplayForm = DisplayForm;
            FormModel.FilterForm = FilterForm;
            FormModel.FormName = FormName;
            FormModel.RptType = RptType;
        }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public ReportBaseController(IReadOnlyAppService<TViewModel> _ReadOnlyAppReportService, IStatCardAppService<TViewModel> statCardAppService)
        {
            ReadOnlyAppReportService = _ReadOnlyAppReportService;
            _statCardAppService = statCardAppService;
            ReportExport = _ReadOnlyAppReportService as IReportExport;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
            FormModel.ControllerName = ControllerName;
            FormModel.DisplayForm = DisplayForm;
            FormModel.FilterForm = FilterForm;
            FormModel.FormName = FormName;
            FormModel.RptType = RptType;
        }

        public virtual IPagination<TViewModel> FilterExecuted(string Parameter)
        {
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            IParameterRequest Param = DeserializeParam(Parameter);
            return FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
        }

        private IParameterRequest DeserializeParam(string Parameter)
        {
            return ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
        }

        public virtual IEnumerable<TViewModel> FilterExecuting(string Parameter)
        {
            return ReadOnlyAppReportService.GetAll(Parameter);
        }

        public abstract Result Initial(FormDataRequest Parameter);

        [HttpGet]
        public ActionResult Index(int? PageNumber)
        {
            FormDataRequest Parameter = new FormDataRequest();
            int _PageIndex = 1;
            if (!PageNumber.Equals(null))
                _PageIndex = (int)PageNumber;
            Initial(Parameter);
            FormModel.PageNumber = DefaultPageNumber;
            FormModel.PageSize = DefaultPageSize;
            try
            {
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            return View("ReportBasePage", FormModel);
        }

        [HttpPost]
        public ActionResult Filter(string parameters)
        {
            FormModel.FilterParameters = parameters;
            FormModel.DataList = FilterExecuted(parameters);
            FormModel.PageNumber = FormModel.DataList.PageNumber;
            FormModel.PageSize = FormModel.DataList.PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public ActionResult TourCard(string Card, string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            if (Param.PageNumber.Equals(0))
                Param.PageNumber = 1;
            if (Param.PageSize.Equals(0))
                Param.PageSize = 10;
            CardModel card = _statCardAppService.GetTourCard(Card, Parameter);
            List<string> Period = new List<string> { card.CurrentPeriod };
            Param.Year = Period.ToArray();
            string jsonParameter = JsonConvert.SerializeObject(Param);
            TempData["StatDataAnalysis"] = card.StatCardList;
            if (card != null)
            {
                card.ControllerName = this.ControllerName;
                card.ActionName = "TourFilter";
                card.ParameterRequest = jsonParameter;
            }
            return PartialView("_PartialStatCard", card);
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;
            FormModel.FilterParameters = Parameter;
            return View("TourReportBasePage", FormModel);
        }

        public ActionResult AnalysisList(IEnumerable<IStatDataAnalysis> statDataAnalysis)
        {
            return PartialView("_PartialStatAnalysis", statDataAnalysis);
        }

        [PagingAttribute]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            try
            {
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                IParameterRequest Param = DeserializeParam(Parameter.FilterParameters);
                if (Param.PageSize == 0)
                    Param.PageSize = DefaultPageSize;
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        //[LogActionFilter(UserID = "Guest", RptName = "123")]
        [LogActionFilter(UserID = "Guest", RptName = "")]
        [Throttle(TimeUnit = TimeUnit.Second, Count = 1)]
        public JsonResult Export(string FileType, string Parameter)
        {
            ViewData["fileName"] = this.FormName + "." + FileType;
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            //通知UI所撈的資料是否為空
            bool FilterDateResult = true;
            if (FilterDate.Count() == 0)
                FilterDateResult = false;
            string exportFileName = string.Empty;
            SaveOptions fileType;
            switch (FileType)
            {
                case "xlsx":
                    fileType = SaveOptions.XlsxDefault;
                    break;

                case "ods":
                    fileType = SaveOptions.OdsDefault;
                    break;

                case "csv":
                    fileType = SaveOptions.CsvDefault;
                    break;

                default:
                    fileType = SaveOptions.XlsxDefault;
                    break;
            }
            var fileName = string.Format("{0}.{1}", this.FormName, FileType);
            string fullPath = Path.Combine(Server.MapPath("~/Temp"), fileName);
            string handle = Guid.NewGuid().ToString();
            TempData["Guid"] = handle;
            using (var memoryStream = new MemoryStream())
            {
                ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterDate, SheetHeader, SheetColumn, "Current", ReportExport.ExportStatisticalDefinition(User.Identity.IsAuthenticated));
                ExportFile.Save(memoryStream, fileType);
                TempData[handle] = memoryStream.ToArray();
                memoryStream.Close();
            }
            return Json(new { handle, fileName, fileResult = FilterDateResult });
        }

        [HttpGet]
        //[DeleteFileAttribute]
        public ActionResult Download(string fileGuid, string filename)
        {
            if (TempData["Guid"] != null)
                fileGuid = TempData["Guid"].ToString();
            if (TempData[fileGuid] != null)
            {
                byte[] data = TempData[fileGuid] as byte[];
                TempData.Remove(fileGuid);  // Cleanup session data
                                            //excel
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
            }
            else
            {
                return new EmptyResult();
            }
        }

        public ActionResult CreateUniversityList(string[] BuildType, string[] UniversityType, string RptType)
        {
            IEnumerable<UniversityMtlViewModel> resultTable;
            if (RptType == "財務類")
            {
                //resultTable = DropDownList.GetUniversityMtlList();
                if (BuildType.Contains("PUBLIC"))
                    resultTable = DropDownList.GetPublicUniversityMtlList();
                else
                    resultTable = DropDownList.GetPrivateUniversityMtlList();
            }
            else
                resultTable = DropDownList.GetCurrentUniversityMtlList();

            if (BuildType != null)
                resultTable = resultTable.Where(x => BuildType.Contains(x.BUILD_TYPE.ToUpper()));
            if (UniversityType != null)
                resultTable = resultTable.Where(x => UniversityType.Contains(x.UNIVERSITY_TYPE));

            resultTable = (from build in resultTable
                           select new UniversityMtlViewModel()
                           {
                               UNIVERSITY_KEY = build.UNIVERSITY_KEY,
                               STAT_UNIVERSITY_ID = build.STAT_UNIVERSITY_ID,
                               UNIVERSITY_CHT_NAME = build.UNIVERSITY_CHT_NAME,
                           }).ToList();
            ViewBag.universityList = new SelectList(resultTable.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
            return PartialView("_PartialUniversityList");
        }

        //在Controller第一次執行時，強塞HttpContext.Request的資料
        //資料來源：https://sujithin.wordpress.com/2014/06/24/accessing-httpcontext-request-in-a-controllers-constructor-asp-net-mvc/
        protected override void OnActionExecuted(ActionExecutedContext ctx)
        {
            base.OnActionExecuted(ctx);
            ViewData["IsAuthenticated"] = HttpContext.Request.IsAuthenticated;
        }
    }
}