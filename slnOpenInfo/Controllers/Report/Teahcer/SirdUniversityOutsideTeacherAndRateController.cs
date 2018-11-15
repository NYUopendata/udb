using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Teacher;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Teacher;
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

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityOutsideTeacherAndRateController : FilterBaseController<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW, ISirdUniversityOutsideTeacherAndRate>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityOutsideTeacherAndRateController()
            : this(new SirdUniversityOutsideTeacherAndRateService())
        {

        }
        public SirdUniversityOutsideTeacherAndRateController(SirdUniversityOutsideTeacherAndRateService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdUniversityOutsideTeacherAndRate"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdUniversityOutsideTeacherAndRateList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdUniversityOutsideTeacherAndRateFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }
        public override string FormName
        {
			//get { return "教10. 編制外專任教師數及其比率-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//            string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
				//		, "專任教師數"
				//		, "編制外專任教師數-總數", "編制外專任教師數-教授", "編制外專任教師數-副教授", "編制外專任教師數-助理教授", "編制外專任教師數-講師"
				//		//, "編制外專任教師數-專案教學人員小計", "編制外專任教師數-專案教學人員教授", "編制外專任教師數-專案教學人員副教授", "編制外專任教師數-專案教學人員助理教授", "編制外專任教師數-專案教學人員講師"
				//		//, "編制外專任教師數-專業技術人員小計", "編制外專任教師數-專業技術人員教授", "編制外專任教師數-專業技術人員副教授", "編制外專任教師數-專業技術人員助理教授", "編制外專任教師數-專業技術人員講師"
				//		, "編制外專任教師數之比率"
				//};

				//            return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
				//		,  "D_5_COUNT"
				//		,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
				//		, "D_11_COUNT"
				//		//, "D_12_COUNT", "D_13_COUNT" , "D_14_COUNT" , "D_15_COUNT" , "D_16_COUNT" 
				//		//, "D_17_COUNT"
				//};
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
				SirdUniversityOutsideTeacherAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideTeacherAndRateParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
        //public ActionResult TourCard(string Parameter)
        //{
        //    //TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
        //    //Param.PageNumber = base.DefaultPageNumber;
        //    //Param.PageSize = base.DefaultPageSize;
        //    //string jsonParameter = JsonConvert.SerializeObject(Param);
        //    //IEnumerable<SirdEmplotmentCounselorViewModel> FilterCard = FilterAction(Parameter);
        //    //SirdEmplotmentCounselorCardModel card = (from filterdata in FilterCard
        //    //                                         group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
        //    //                                         select new SirdEmplotmentCounselorCardModel()
        //    //                                     {
        //    //                                         Year = TourCard.Key.YEAR,
        //    //                                         Total = TourCard.Sum(x => x.D_5_COUNT) + TourCard.Sum(x => x.D_6_COUNT) ,
        //    //                                          JobTotal = TourCard.Sum(x => x.D_7_COUNT) + TourCard.Sum(x => x.D_8_COUNT),
        //    //                                         Definition = "",
        //    //                                         ParameterRequest = jsonParameter,
        //    //                                         ControllerName = this.ControllerName,
        //    //                                         ActionName = "TourFilter"
        //    //                                     }).SingleOrDefault();
        //    //return PartialView("_PartialSirdEmplotmentCounselorCard", card);
        //}

        public IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterAction(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());
            if (Param.UniversityId != null && Param.UniversityId.Length > 0)
                FilterDate = FilterDate.Where(x => x.UNIVERSITY_KEY.Equals(Param.UniversityKey));
            return FilterDate;
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterDate = FilterAction(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;
            ViewData["AREA_ID"] = Param.AreaId == null ? "N" : Param.AreaId;
            ViewData["AREA_NAME"] = Param.AreaName == null ? "N" : Param.AreaName;
            ViewData["UNIVERSITY_KEY"] = Param.UniversityKey;
            ViewData["UNIVERSITY_ID"] = Param.UniversityId;
            ViewData["UNIVERSITY_NAME"] = Param.UniversityName;
            ViewData["ISCED_ID"] = Param.IscedId == null ? "N" : Param.IscedId;
            ViewData["ISCED_NAME"] = Param.IscedName == null ? "N" : Param.IscedName;
            ViewData["EDU_SYSTEM_ID"] = Param.EduSystemId == null ? "N" : Param.EduSystemId;
            ViewData["EDU_SYSTEM_NAME"] = Param.EduSystemName == null ? "N" : Param.EduSystemName;

            //SirdEmplotmentCounselorParameterRequest EmplotmentCounselor = new SirdEmplotmentCounselorParameterRequest();
            //List<string> universitylist = new List<string>();
            //universitylist.Add(Param.UniversityKey);
            //EmplotmentCounselor.UniversityList = universitylist.ToArray();

            //FormModel.FilterParameters = ParameterTranslate.Serialize(EmplotmentCounselor);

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

            FormModel.Entity = new SirdUniversityOutsideTeacherAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}