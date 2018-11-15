using GemBox.Spreadsheet;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.School;
using OpenData.Models.CustomResult;
using OpenData.Models.ExportModel;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.School;
using OpenData.Models.StatisticalDefinition;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.School
{
    public class StatLibaryController : FilterBaseController<StatLibaryViewModel, OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW, IStatLibary>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatLibaryController()
            : this(new StatLibaryService())
        {

        }
        public StatLibaryController(StatLibaryService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatLibary"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatLibaryList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatLibaryFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }
        public override string FormName
        {
			//get { return "校5.圖書館統計-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}

        public override string[] SheetHeader
        {
            get {
				//string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
				//        //圖書收藏冊數 總類	哲學類	宗教類	自然科學類	應用科學類	社會科學類	史地類(含世界史地類)	語言文學類	藝術類
				//    , "圖書收藏冊數-中文圖書-總類", "圖書收藏冊數-中文圖書-哲學類", "圖書收藏冊數-中文圖書-宗教類", "圖書收藏冊數-中文圖書-自然科學類", "圖書收藏冊數-中文圖書-應用科學類", "圖書收藏冊數-中文圖書-社會科學類", "圖書收藏冊數-中文圖書-史地類(含世界史地類)", "圖書收藏冊數-中文圖書-語言文學類", "圖書收藏冊數-中文圖書-藝術類"
				//    ,"圖書收藏冊數-外文圖書","期刊合訂本(含未以圖書編目/冊數)" 
				//    ,"電子資料(種)-線上資料庫(種)","電子資料(種)-光碟及其他類型資料庫(種)","電子資料(種)-電子期刊(種)","電子資料(種)-電子書(種)"
				//    ,"視聽資料(件)"
				//    ,"現期書報(種)-報紙(種)","現期書報(種)期刊-中日文(種)","現期書報(種)期刊-西文(種)","現期書報(種)-圖書閱覽座位數"
				//    ,"圖書館服務(人次)-借書(含視聽資料及其他館藏)人次","圖書館服務(人次)-圖書(含視聽資料及其他館藏)借閱冊數","圖書館服務(人次)-線上及光碟資料庫(含電子書及電子期刊)檢索人次"
				//};
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get {
				//string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
				//        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
				//        , "D_20_COUNT" , "D_21_COUNT" , "D_22_COUNT" , "D_23_COUNT" , "D_24_COUNT" , "D_25_COUNT" , "D_26_COUNT", "D_27_COUNT"
				//};
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        
        public override IEnumerable<StatLibaryViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatLibaryViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatLibaryParameterRequest parameters = JsonConvert.DeserializeObject<StatLibaryParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData;
        }

        //[ChildActionOnly]
        public ActionResult TourCard(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            Param.PageNumber = base.DefaultPageNumber;
            Param.PageSize = base.DefaultPageSize;
            string jsonParameter = JsonConvert.SerializeObject(Param);
            IEnumerable<StatLibaryViewModel> FilterCard = FilterAction(Parameter);
            List<StatAccommodationStatusCardModel> card = (from filterdata in FilterCard
                                                               select new StatAccommodationStatusCardModel()
                                                               {
                                                                   Year = filterdata.YEAR,
                                                                   //CountyName= filterdata.COUNTY_NAME,
                                                                   AccommodationRate = filterdata.D_12_COUNT,
                                                                   Definition = "",
                                                                   ParameterRequest = jsonParameter,
                                                                   ControllerName = this.ControllerName,
                                                                   ActionName = "TourFilter"
                                                               }).ToList();
            return PartialView("_PartialStatAccommodationStatusCard", card);
        }

        public IEnumerable<StatLibaryViewModel> FilterAction(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<StatLibaryViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());
            if (Param.UniversityId != null && Param.UniversityId.Length > 0)
                FilterDate = FilterDate.Where(x => x.UNIVERSITY_KEY.Equals(Param.UniversityKey));
            return FilterDate;
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<StatLibaryViewModel> FilterDate = FilterAction(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;          
            ViewData["UNIVERSITY_KEY"] = Param.UniversityKey;
            ViewData["UNIVERSITY_ID"] = Param.UniversityId;
            ViewData["UNIVERSITY_NAME"] = Param.UniversityName;
            ViewData["ISCED_ID"] = Param.IscedId == null ? "N" : Param.IscedId;
            ViewData["ISCED_NAME"] = Param.IscedName == null ? "N" : Param.IscedName;
            ViewData["EDU_SYSTEM_ID"] = Param.EduSystemId == null ? "N" : Param.EduSystemId;
            ViewData["EDU_SYSTEM_NAME"] = Param.EduSystemName == null ? "N" : Param.EduSystemName;
            return View("TourReportBasePage", FormModel);
        }

        public ActionResult TourRead(FormDataRequest Parameter)
        {
            try
            {
                if (!string.IsNullOrEmpty(Parameter.FilterParameters))
                    FormModel.DataList = FilterAction(Parameter.FilterParameters).AsPagination(Parameter.PageNumber, Parameter.PageSize);
                if (Parameter.PageSize == 0)
                    Parameter.PageSize = DefaultPageSize;
                if (FormModel.DataList == null)
                {
                    FormModel.DataList = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll()).AsPagination(Parameter.PageNumber, Parameter.PageSize);
                }
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Tech" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();


            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            FormModel.Entity = new StatLibaryViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }


}