using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.Repository;
using GemBox.Spreadsheet;
using OpenData.Models.CustomResult;
using System.Data;
using OpenData.Models.ComBoBoxList;
using System.IO;
using OpenData.ActionFilter;
using IP_Web.Service.System.ViewModel;
using IP_Web.Domain.Service.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.MemoryCache;
using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.Form.FormModel;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.ReportBase
{
    public abstract class FilterBaseController<TViewModel, TEntity, TRepository> : Controller, IBaseController<TViewModel, TEntity, TRepository>, IReportFormAction<TViewModel>
        , IFilterFormInfo
            where TEntity : class
    {
        /// <summary>
        /// 控制器名稱
        /// </summary>
        public string ControllerName { get; set; }

        /// <summary>
        /// 顯示頁面
        /// </summary>
        public string DisplayForm { get; set; }

        /// <summary>
        /// 查詢條件介面
        /// </summary>
        public string FilterForm { get; set; }

        /// <summary>
        /// 表冊種類
        /// </summary>
        public string RptType { get; set; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        public string FormName { get; set; }

        /// <summary>
        /// 匯出檔案表頭
        /// </summary>
        public abstract string[] SheetHeader { get; }

        /// <summary>
        /// 匯出檔案欄位
        /// </summary>
        public abstract string[] SheetColumn { get; }

        /// <summary>
        /// 頁面Model
        /// </summary>
        public FormModel<TViewModel> FormModel { get; set; }

        /// <summary>
        /// 表冊基礎資料表
        /// </summary>
        private RepositoryBase<TEntity> Entity;

        /// <summary>
        /// 表冊邏輯
        /// </summary>
        protected IService<TViewModel, TEntity, TRepository> Service;

        /// <summary>
        /// 執行結果
        /// </summary>
        protected Result result;

        protected int DefaultPageNumber = 1;
        protected int CurrentPageNumber { get; set; }
        protected int DefaultPageSize = 10;
        protected int CurrentPageSize { get; set; }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public FilterBaseController(IService<TViewModel, TEntity, TRepository> service)
        {
            //string[] ReportStatisticalDefinition = service.ReportStatisticalDefinition();
            Service = service;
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
            return FilterDate.AsPagination(CurrentPageNumber, CurrentPageSize);
        }

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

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
                if (FormModel.DataList == null)
                {
                    //MemoryCache.Cache.Get(this.FormName, () => Service.GetAll()).AsPagination(_PageIndex);
                }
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

        [PagingAttribute]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            try
            {
                if (!string.IsNullOrEmpty(Parameter.FilterParameters))
                    FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                if (Parameter.PageSize == 0)
                    Parameter.PageSize = DefaultPageSize;
                if (FormModel.DataList == null)
                {
                    FormModel.DataList = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll()).AsPagination(Parameter.PageNumber, Parameter.PageSize);
                    //FormModel.DataList = Service.GetAll().AsPagination(_PageIndex);
                }
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
                //FormModel.DataList = Service.GetAll().AsPagination(Parameter.PageNumber, Parameter.PageSize);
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
            //Stopwatch s = new Stopwatch();
            //開始計時
            //s.Start();
            //DataTable dt = GenerateTable.Generate(FilterDate, SheetColumn);
            ////停止計時
            //s.Stop();
            //var e = string.Format("GenerateTable It takes {0}", s.Elapsed.ToString());
            //Trace.WriteLine(e);
            //s.Reset();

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
            //DownloadLog download= new DownloadLog("Guest", this.FormName+FileType);
            //LogActionFilterAttribute actionfilter = new LogActionFilterAttribute();
            //actionfilter.GetTblName("Guest", this.FormName + FileType);

            var fileName = string.Format("{0}.{1}", this.FormName, FileType);
            string fullPath = Path.Combine(Server.MapPath("~/Temp"), fileName);

            string handle = Guid.NewGuid().ToString();
            TempData["Guid"] = handle;
            using (var memoryStream = new MemoryStream())
            {
                ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterDate, SheetHeader, SheetColumn, "Current", null,FileType);
                //ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterDate, SheetHeader, SheetColumn, "Current", ReportDefinition.ReportStatisticalDefinition(ControllerName));
                ExportFile.Save(memoryStream, fileType);
                //FileStream file = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
                //memoryStream.WriteTo(file);

                TempData[handle] = memoryStream.ToArray();
                //file.Close();
                //workbook.SaveAs(memoryStream);
                //memoryStream.WriteTo(context.HttpContext.Response.OutputStream);
                //context.HttpContext.Response.BinaryWrite(memoryStream.ToArray());
                memoryStream.Close();
            }

            //ExportExcekResult<M> fileresult = new ExportExcekResult<M>("application/application/vnd.ms-excel")
            //{
            //    SheetName = "Current",
            //    FileName = string.Format("{0}.{1}", this.FormName, FileType),
            //    FileType = fileType,
            //    StatisticalDefinition = ReportDefinition.ReportStatisticalDefinition(ControllerName),
            //    Header = SheetHeader,
            //    Columns = SheetColumn,
            //    EntityData = FilterDate,
            //    ExportData = dt
            //};

            return Json(new { handle = handle, fileName = fileName, fileResult = FilterDateResult });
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
                //ods
                //return File(data, "application/vnd.oasis.opendocument.spreadsheet", filename);
                //csv
                //return File(data, "text/csv", filename);
            }
            else
            {
                // Log the error if you want
                return new EmptyResult();
            }

            //get the temp folder and file path in server
            //string fullPath = Path.Combine(Server.MapPath("~/temp"), file);

            //return the file for download, this is an Excel
            //so I set the file content type to "application/vnd.ms-excel"
            //return File(fullPath, "application/vnd.ms-excel", file);
        }

        public ActionResult CreateUniversityList(string[] BuildType, string[] UniversityType)
        {
            IEnumerable<UniversityMtlViewModel> resultTable = DropDownList.GetCurrentUniversityMtlList();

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

    //public class DownloadLog : ActionFilterAttribute
    //{
    //	public string USER_ID { get; set; }
    //	public string SYSTEM_NAME { get; set; }

    //	public DownloadLog(string user_id,string system_name)
    //	{
    //		this.USER_ID = user_id;
    //		this.SYSTEM_NAME = system_name;
    //	}

    //	public override void OnActionExecuted(ActionExecutedContext filterContext)
    //	{
    //		base.OnActionExecuted(filterContext);
    //	}

    //	static object lockLog = new object();
    //	public override void OnResultExecuted(ResultExecutedContext filterContext)
    //	{
    //		string n = this.SYSTEM_NAME;
    //		DateTime date = DateTime.Now;
    //		string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
    //		string today = date.ToString("yyy/MM/dd");

    //		if (!Directory.Exists(@"e:\log"))
    //		{
    //			Directory.CreateDirectory(@"e:\log");
    //		}

    //		DownloadCout();

    //		lock (lockLog)
    //		{
    //			//File.AppendAllText("D:\\Thisway_Log\\" + today + ".txt", "\r\n" + TodyMillisecond + "：" + e);
    //			File.AppendAllText(@"e:\log\" +today + ".txt", "\r\n" + todaytime + ":" + this.USER_ID+" "+this.SYSTEM_NAME +" 下載:"+downloadcount);
    //		}
    //	}
    //	public int downloadcount { get; set; }
    //	public void DownloadCout()
    //	{
    //		downloadcount += 1;
    //	}

    //}
}