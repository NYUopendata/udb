using GemBox.Spreadsheet;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.System.ViewModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenData.ActionFilter;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CustomResult;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Entities.StatCard;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.PageParameter;
using Infrastructure.WebExtension.Form;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.Helper.Result.Interface;
using System.Text;
using System.Diagnostics;
using IP_Web.Domain.ViewModel;
using IP_Web.Domain.Report;
using System.Net;
using System.Configuration;
using Infrastructure.Helper.Log;
using System.Text.RegularExpressions;

namespace OpenData.Controllers.ReportBase
{
    [ActionTimeAttribute]
    public abstract class ReportBaseController<TViewModel> : Controller, IBaseController<TViewModel>, IReportFormAction<TViewModel>
        //, IFilterFormInfo
            where TViewModel : class
    {
        /// <summary>
        /// 統計卡片
        /// </summary>
        public abstract string CardForm { get; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        public string FormName => ReportExport.ExportSheetFormName;

        /// <summary>
        /// 匯出檔案表頭
        /// </summary>
        public string[] SheetHeader => ReportExport.ExportSheetHeader(FormName, User.Identity.IsAuthenticated);

        /// <summary>
        /// 匯出檔案欄位
        /// </summary>
        public string[] SheetColumn => ReportExport.ExportSheetColumn(User.Identity.IsAuthenticated);

        public string MoneyUnit => ReportExport.MoneyUnit;

        /// <summary>
        /// 頁面Model
        /// </summary>
        public IReadOnlyReportModel<TViewModel> FormModel { get; set; }

        public IReadOnlyAppService<TViewModel> ReadOnlyAppReportService;
        protected IReportExport ReportExport;
        protected IStatCardAppService<TViewModel> _statCardAppService;

        /// <summary>
        /// 執行結果
        /// </summary>
        protected Result result;

        protected int DefaultPageNumber = 1;

        protected int DefaultPageSize = 10;

        private readonly int[] _allowedPageSizes = new[] { 10, 50, 100 };

        private static readonly Regex SuspiciousFilterParameterPattern = new Regex(
            @"(\b(select|union|from|where|join|or|and|insert|update|delete|drop|exec|execute)\b|--|/\*|\*/|;|\bpg_sleep\b|\bsleep\b|\bwaitfor\b|\bbenchmark\b)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

        /// <summary>
        /// 匯出環境參數
        /// </summary>
        private string device = Dns.GetHostName();

        private string storagepath = ConfigurationSettings.AppSettings["exportGuidFile"];

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public ReportBaseController(IReadOnlyAppService<TViewModel> _ReadOnlyAppReportService, IReadOnlyReportModel<TViewModel> formModel)
        {
            ReadOnlyAppReportService = _ReadOnlyAppReportService;
            ReportExport = _ReadOnlyAppReportService as IReportExport;
            FormModel = formModel;
            result = new Result(true);
            FormModel.FormName = FormName;
        }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public ReportBaseController(IReadOnlyAppService<TViewModel> _ReadOnlyAppReportService, IStatCardAppService<TViewModel> statCardAppService, IReadOnlyReportModel<TViewModel> formModel)
        {
            ReadOnlyAppReportService = _ReadOnlyAppReportService;
            _statCardAppService = statCardAppService;
            ReportExport = _ReadOnlyAppReportService as IReportExport;
            FormModel = formModel;
            result = new Result(true);
            FormModel.FormName = FormName;
        }

        public virtual IPagination<TViewModel> FilterExecuted(string Parameter)
        {
            var pagination = NormalizePagination(Parameter, out var safeParameter);
            IEnumerable<TViewModel> FilterDate = FilterExecuting(safeParameter);
            return FilterDate.AsPagination(pagination.PageNumber, pagination.PageSize);
        }

        private IParameterRequest DeserializeParam(string Parameter)
        {
            return ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
        }

        private ParameterRequest NormalizePagination(string parameter, out string normalizedParameter)
        {
            normalizedParameter = string.IsNullOrWhiteSpace(parameter) ? "{}" : parameter;
            ParameterRequest pagination = new ParameterRequest { PageNumber = DefaultPageNumber, PageSize = DefaultPageSize };

            try
            {
                var jObject = JObject.Parse(normalizedParameter);

                var pageSizeToken = jObject["PageSize"];
                if (pageSizeToken != null)
                {
                    int requestedSize;
                    if (pageSizeToken.Type == JTokenType.Integer)
                    {
                        requestedSize = (int)pageSizeToken;
                        pagination.PageSize = _allowedPageSizes.Contains(requestedSize) ? requestedSize : DefaultPageSize;
                    }
                    else if (pageSizeToken.Type == JTokenType.String && int.TryParse((string)pageSizeToken, out requestedSize))
                    {
                        pagination.PageSize = _allowedPageSizes.Contains(requestedSize) ? requestedSize : DefaultPageSize;
                    }
                    else
                    {
                        pagination.PageSize = DefaultPageSize;
                    }

                    jObject["PageSize"] = pagination.PageSize;
                }
                else
                {
                    pagination.PageSize = DefaultPageSize;
                    jObject["PageSize"] = pagination.PageSize;
                }

                var pageNumberToken = jObject["PageNumber"];
                if (pageNumberToken != null)
                {
                    int requestedNumber;
                    if (pageNumberToken.Type == JTokenType.Integer)
                    {
                        requestedNumber = (int)pageNumberToken;
                        pagination.PageNumber = requestedNumber < 1 ? DefaultPageNumber : requestedNumber;
                    }
                    else if (pageNumberToken.Type == JTokenType.String && int.TryParse((string)pageNumberToken, out requestedNumber))
                    {
                        pagination.PageNumber = requestedNumber < 1 ? DefaultPageNumber : requestedNumber;
                    }
                    else
                    {
                        pagination.PageNumber = DefaultPageNumber;
                    }

                    jObject["PageNumber"] = pagination.PageNumber;
                }
                else
                {
                    pagination.PageNumber = DefaultPageNumber;
                    jObject["PageNumber"] = pagination.PageNumber;
                }

                normalizedParameter = jObject.ToString(Formatting.None);
            }
            catch
            {
                pagination.PageNumber = DefaultPageNumber;
                pagination.PageSize = DefaultPageSize;
                normalizedParameter = JsonConvert.SerializeObject(pagination);
            }

            return pagination;
        }

        public virtual IEnumerable<TViewModel> FilterExecuting(string Parameter)
        {
            if (!string.IsNullOrWhiteSpace(Parameter) && SuspiciousFilterParameterPattern.IsMatch(Parameter))
            {
                Console.WriteLine("輸入包含不合法字元。");
                return new List<TViewModel>();
            }

            return ReadOnlyAppReportService.GetAll(Parameter);
        }

        public abstract IResult Initial(FormDataRequest Parameter);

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
            var pagination = NormalizePagination(parameters, out var safeParameters);
            FormModel.FilterParameters = safeParameters;
            FormModel.DataList = FilterExecuting(safeParameters).AsPagination(pagination.PageNumber, pagination.PageSize);
            FormModel.PageNumber = pagination.PageNumber;
            FormModel.PageSize = pagination.PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public ActionResult TourCard(string Card, string Parameter)
        {
            Card = "Parameter";
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            StatCardModel card = _statCardAppService.GetTourCard(Card, Parameter);
            if (card != null)
            {
                card.ControllerName = ControllerContext.RouteData.Values["controller"].ToString(); ;
                card.ActionName = "TourFilter";
            }
            if (Param.AuditStatus != null && Param.AuditStatus.Equals("Y"))
                return PartialView("_PartialAuditStatCard", card);
            else
                return PartialView("_PartialStatCard", card);
        }

        public ActionResult TourFilter(string Parameter)
        {
            var pagination = NormalizePagination(Parameter, out var safeParameters);
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(safeParameters);
            IEnumerable<TViewModel> FilterDate = FilterExecuting(safeParameters);
            FormModel.DataList = FilterDate.AsPagination(pagination.PageNumber, pagination.PageSize);
            FormModel.PageNumber = pagination.PageNumber;
            FormModel.PageSize = pagination.PageSize;
            FormModel.FilterParameters = safeParameters;
            return View("TourReportBasePage", FormModel);
        }

        [PagingAttribute]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            try
            {
                var pagination = NormalizePagination(Parameter.FilterParameters, out var safeParameters);
                FormModel.DataList = FilterExecuting(safeParameters).AsPagination(pagination.PageNumber, pagination.PageSize);
                FormModel.PageNumber = pagination.PageNumber;
                FormModel.PageSize = pagination.PageSize;
                FormModel.FilterParameters = safeParameters;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        [PagingAttribute]
        [ActionName("PartialRead")]
        public virtual ActionResult PartialRead(FormDataRequest Parameter)
        {
            try
            {
                var pagination = NormalizePagination(Parameter.FilterParameters, out var safeParameters);
                FormModel.DataList = FilterExecuting(safeParameters).AsPagination(pagination.PageNumber, pagination.PageSize);
                FormModel.PageNumber = pagination.PageNumber;
                FormModel.PageSize = pagination.PageSize;
                FormModel.FilterParameters = safeParameters;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        [LogActionFilter(UserID = "Guest", RptName = "")]
        [Throttle(TimeUnit = TimeUnit.Second, Count = 1)]
        public JsonResult Export(string FileType, string Parameter)
        {
            try
            {
                var pagination = NormalizePagination(Parameter, out var safeParameters);

                ViewData["fileName"] = this.FormName + "." + FileType;

                IEnumerable<TViewModel> FilterDate = FilterExecuting(safeParameters).AsPagination(pagination.PageNumber, pagination.PageSize);
                bool FilterDateResult = FilterDate.Any();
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
                        CsvSaveOptions csvCustom = new CsvSaveOptions(CsvType.CommaDelimited);
                        csvCustom.Encoding = new UTF8Encoding(false);
                        fileType = csvCustom;
                        break;

                    default:
                        fileType = SaveOptions.XlsxDefault;
                        break;
                }
                var fileName = string.Format("{0}.{1}", this.FormName, FileType);
                string LocalTempPath = Server.MapPath("~/Temp");

                string handle = $"{device}-{Guid.NewGuid().ToString()}";
                string exportPath = $"{storagepath}/{DateTime.Now.ToString("yyyyMMdd")}/{handle}";
                string fullPath = Path.Combine(exportPath, fileName);

                if (!Directory.Exists(exportPath))
                    Directory.CreateDirectory(exportPath);

                //TempData[handle] = handle;

                // 取得 SheetHeader 和 SheetColumn
                var sheetHeader = SheetHeader;
                var sheetColumn = SheetColumn;

                // 驗證 SheetHeader 是否有效
                if (sheetHeader == null || sheetHeader.Length == 0 || string.IsNullOrEmpty(sheetHeader[0]))
                {
                    string errorLogPath = $@"\\140.125.243.83\debainSmb\webserver\opendata\web\ErrorLog";
                    new WriteLog().Log($"Export Error: SheetHeader is null or empty. Controller: {ControllerContext.Controller}, User Authenticated: {User.Identity.IsAuthenticated}, Request: {ControllerContext.HttpContext.Request.Url}", errorLogPath);
                    return Json(new { success = false, message = "匯出設定錯誤，請聯絡管理員" });
                }

                Stopwatch s = new Stopwatch();
                s.Start();
                using (var memoryStream = new MemoryStream())
                {
                    IP_Web.Domain.Report.GenerateExcel<TViewModel> exportData = new IP_Web.Domain.Report.GenerateExcel<TViewModel>(FilterDate, sheetHeader[0]);
                    ExcelFile ExportFile = new ExcelFile();
                    try
                    {
                        ExportFile = exportData.EntityToExcel(sheetHeader, sheetColumn, ReportExport.ExportStatisticalDefinition(User.Identity.IsAuthenticated), FileType, ReportExport.MoneyUnit);
                    }
                    catch (Exception ex)
                    {
                        var error = ex.Message;
                        string errorLogPath = $@"\\140.125.243.83\debainSmb\webserver\opendata\web\ErrorLog";
                        new WriteLog().Log($"Export Error in EntityToExcel: {error}, Request: {ControllerContext.HttpContext.Request.Url}", errorLogPath);
                        throw;
                    }

                    ExportFile.Save(fullPath, fileType);

                    memoryStream.Close();
                }
                s.Stop();
                var e = $"{sheetHeader[0]}  Gembox create excel it takes {s.Elapsed}";
                Trace.WriteLine(e);
                s.Reset();
                return Json(new { handle, fileName, fileResult = FilterDateResult });
            }
            catch (Exception ex)
            {
                string errorLogPath = $@"\\140.125.243.83\debainSmb\webserver\opendata\web\ErrorLog";
                new WriteLog().Log($"Export Error: {ex.Message}, StackTrace: {ex.StackTrace}, Request: {ControllerContext.HttpContext.Request.Url}", errorLogPath);
                return Json(new { success = false, message = $"匯出失敗: {ex.Message}" });
            }
        }

        [HttpGet]
        [DeleteFileAttribute]
        public ActionResult Download(string fileGuid, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Regex.IsMatch(fileName, @"[\/\\:]"))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "The file name contains invalid characters.");

            string exportPath = $@"{storagepath}{DateTime.Now.ToString("yyyyMMdd")}\{fileGuid}";
            string file = Path.Combine(exportPath, fileName);
            if (!System.IO.File.Exists(file))
            {
                string errorLogPath = $@"\\140.125.243.83\debainSmb\webserver\opendata\web\ErrorLog";
                new WriteLog().Log($"{ControllerContext.HttpContext.Request.Url}||controller:{ControllerContext.Controller}||browser:{ControllerContext.HttpContext.Request.Browser}{ControllerContext.HttpContext.Request.Browser.Version}||ip:{ControllerContext.HttpContext.Request.UserHostAddress}{ControllerContext.HttpContext.Request.ServerVariables["REMOTE_ADDR"]}", errorLogPath);
                return Content($@"操作頻繁,請稍後再次下載，若再次發生請與管理者連絡確認,request:{ControllerContext.HttpContext.Request.Url}");
            }

            string contentType = MimeMapping.GetMimeMapping(file);

            FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read);
            return File(fileStream, contentType, fileName);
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