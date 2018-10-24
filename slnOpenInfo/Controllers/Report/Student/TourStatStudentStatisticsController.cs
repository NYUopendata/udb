using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Service.BaseModel;
using IP_Web.Service.Student.OpenData;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Student
{
    public class TourStatStudentStatisticsController : FilterBaseController<StatStudentViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW, IStatStudent>
    {

        public TourStatStudentStatisticsController()
            : this(new StatStudentService())
        {

        }
        public TourStatStudentStatisticsController(StatStudentService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "TourStatStudentStatistics"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatStudentList"; }
        }

        public override string FilterForm
        {
            get { return String.Empty; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }
        public override string FormName
        {
            get { return "正式學籍在學學生人數-以「系(所)」統計"; }
        }
        public override string[] SheetHeader
        {
            get
            {
                string[] sheet_header =  {"校9.提供一年級學生住宿人數及其比率-以「校」統計","學年度", "設立別", "學校類別", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)", "在學學生數小計"
                    , "自有宿舍住宿人數男", "自有宿舍住宿人數女","小計","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女","學校提供一年級學生住宿之比例" };
                return sheet_header;
            }
        }
        public override string[] SheetColumn
        {
            get
            {
                string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_NAME", "COUNTY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
                return columnList;
            }
        }
        public override IEnumerable<StatStudentViewModel> FilterExecuting(string Parameter)
        {
            TourParameterRequest parameters;
            using (var ms = new MemoryStream(Encoding.Unicode.GetBytes(Parameter)))
            {
                // Deserialization from JSON  
                DataContractJsonSerializer deserializer = new DataContractJsonSerializer(typeof(TourParameterRequest));
                parameters = (TourParameterRequest)deserializer.ReadObject(ms);
            }
            IEnumerable<StatStudentViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());

            //if (parameters.Year != null && parameters.Year.Length > 0)
            //    FilterDate = FilterDate.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
            //if (parameters.BuildType != null && parameters.BuildType.Length > 0)
            //    FilterDate = FilterDate.Where(x => parameters.BuildType.Contains(x.UKIND.ToUpper()));
            //if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
            //    FilterDate = FilterDate.Where(x => parameters.UniversityType.Contains(x.UTYPE));
            if (parameters.UniversityId != null && parameters.UniversityId.Length > 0)
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(parameters.UniversityId));
            if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                FilterData = FilterData.Where(x => x.ISCED_ID.Contains(parameters.IscedId));
            if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                FilterData = FilterData.Where(x => parameters.EduSystemId.Contains(x.HEIP_SYSTEM_ID));
            ViewData["UNIVERSITY_ID"] = parameters.UniversityId;
            ViewData["ISCED"] = parameters.IscedId == string.Empty ? "N" : parameters.IscedId;
            ViewData["DEP_DET_TYPE"] = parameters.EduSystemId == string.Empty ? "N" : parameters.EduSystemId;
            base.CurrentPageNumber = parameters.PageNumber;
            base.CurrentPageSize = parameters.PageSize;
            return FilterData;

        }

        public ActionResult TourFilter(TourParameterRequest TourParameterRequest)
        {
            IEnumerable<StatStudentViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());

            if (TourParameterRequest.UniversityId != null && !string.IsNullOrEmpty(TourParameterRequest.UniversityId))
                FilterDate = FilterDate.Where(x => TourParameterRequest.UniversityId.Contains(x.UNIVERSITY_ID));
            if (TourParameterRequest.IscedId != null && TourParameterRequest.IscedId.Length > 0 && TourParameterRequest.IscedId != "N")
                FilterDate = FilterDate.Where(x => x.ISCED_ID.Contains(TourParameterRequest.IscedId));
            if (TourParameterRequest.EduSystemId != null && TourParameterRequest.EduSystemId.Length > 0 && TourParameterRequest.EduSystemId != "N")
                FilterDate = FilterDate.Where(x => TourParameterRequest.EduSystemId.Contains(x.HEIP_SYSTEM_ID));
            FormModel.DataList = FilterDate.AsPagination(1, 10);


            ViewData["PageNumber"] = 1;
            ViewData["PageSize"] = 10;
            ViewData["UNIVERSITY_ID"] = TourParameterRequest.UniversityId;
            ViewData["ISCED"] = TourParameterRequest.IscedId == string.Empty?"N": TourParameterRequest.IscedId;
            ViewData["DEP_DET_TYPE"] = TourParameterRequest.EduSystemId == string.Empty ? "N" : TourParameterRequest.EduSystemId;
            return View("TourReportBasePage", FormModel);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = ContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), "SYS_B_UNIVERSITY")
               .Where(x => x.ACTIVE.Equals("Y") && x.IS_OLD.Equals("N") && allowedUniversityType.Contains(x.UNIVERSITY_TYPE)).OrderBy(x => x.UNIVERSITY_ID).Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).AsNoTracking().ToList();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();


            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}