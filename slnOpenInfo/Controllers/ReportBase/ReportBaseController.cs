using GemBox.Spreadsheet;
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
using System.Text.RegularExpressions;
using IP_Web.Domain.ViewModel;
using IP_Web.Domain.Report;
using System.Net;
using System.Configuration;
using Infrastructure.Helper.Log;
using Infrastructure.Helper.Validation.Specifications;
using OpenData.Validators;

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
            if (!new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter))
                throw new InvalidOperationException("參數格式錯誤");
            ParameterRequest Param = DeserializeParam<ParameterRequest>(Parameter);
            var pagingResult = new ReportPagingParameterValidator().Valid(Param);
            if (!pagingResult.IsValid)
                throw new InvalidOperationException("分頁參數無效");
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            return FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
        }

        private TParameter DeserializeParam<TParameter>(string Parameter)
        {
            try
            {
                return ParameterTranslate.Deserialize<TParameter>(Parameter);
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("參數格式錯誤");
            }
        }

        public virtual IEnumerable<TViewModel> FilterExecuting(string Parameter)
        {
            if (!new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter))
                throw new InvalidOperationException("參數格式錯誤");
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
            FormModel.FilterParameters = parameters;
            FormModel.DataList = FilterExecuted(parameters);
            FormModel.PageNumber = FormModel.DataList.PageNumber;
            FormModel.PageSize = FormModel.DataList.PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public ActionResult TourCard(string Card, string Parameter)
        {
            if (!new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TourParameterRequest Param;
            try
            {
                Param = DeserializeParam<TourParameterRequest>(Parameter);
            }
            catch (InvalidOperationException)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var cardValidation = new TourCardParameterValidator().Valid(Param);
            if (!cardValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Card = "Parameter";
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
            if (!new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TourParameterRequest Param;
            try
            {
                Param = DeserializeParam<TourParameterRequest>(Parameter);
            }
            catch (InvalidOperationException)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var pagingResult = new ReportPagingParameterValidator().Valid(Param);
            if (!pagingResult.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;
            FormModel.FilterParameters = Parameter;
            return View("TourReportBasePage", FormModel);
        }

        [PagingAttribute]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            var formValidation = new FormDataRequestPagingValidator().Valid(Parameter);
            if (!formValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            try
            {
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                ParameterRequest Param = DeserializeParam<ParameterRequest>(Parameter.FilterParameters);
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
        [PagingAttribute]
        [ActionName("PartialRead")]
        public virtual ActionResult PartialRead(FormDataRequest Parameter)
        {
            var formValidation = new FormDataRequestPagingValidator().Valid(Parameter);
            if (!formValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            try
            {
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                ParameterRequest Param = DeserializeParam<ParameterRequest>(Parameter.FilterParameters);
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
        [LogActionFilter(UserID = "Guest", RptName = "")]
        [Throttle(TimeUnit = TimeUnit.Second, Count = 1)]
        public JsonResult Export(string FileType, string Parameter)
        {
            try
            {
                if (!new ExportFileTypeAllowedSpecification().IsSatisfiedBy(FileType))
                    return Json(new { success = false, message = "不支援的檔案格式" });

                if (!new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter))
                    return Json(new { success = false, message = "參數格式錯誤" });

                var exportParam = DeserializeParam<ParameterRequest>(Parameter);
                var exportValidation = new ExportParameterValidator().Valid(exportParam);
                if (!exportValidation.IsValid)
                    return Json(new { success = false, message = "請求參數無效" });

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
            catch (InvalidOperationException ex)
            {
                // 安全驗證失敗：返回 400 Bad Request 並使用通用訊息
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(new { success = false, message = ex.Message == "參數格式錯誤" ? "參數格式錯誤" : "請求參數無效" });
            }
            catch (Exception ex)
            {
                // 一般錯誤：返回 500 Internal Server Error
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json(new { success = false, message = "系統錯誤，請稍後再試" });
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