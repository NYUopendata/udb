using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Research;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Research;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Research
{
    public class SirdInternationalAndCorssStraitSeminarController : FilterBaseController<SirdInternationalAndCorssStraitSeminarViewModel, OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, ISirdInternationalAndCorssStraitSeminar>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdInternationalAndCorssStraitSeminarController()
            : this(new SirdInternationalAndCorssStraitSeminarService())
        {

        }
        public SirdInternationalAndCorssStraitSeminarController(SirdInternationalAndCorssStraitSeminarService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdInternationalAndCorssStraitSeminar"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdInternationalAndCorssStraitSeminarList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdInternationalAndCorssStraitSeminarFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }
        public override string FormName
        {
			//get { return "研7. 學校辦理國際及兩岸學術交流活動統計-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//           string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "合作學校國別(地區)區域別"
				//	, "與國外及兩岸大學建立姊妹校數"/*, "建立跨國學位合作(雙聯學制)學校數"*/
				//, "與國外及兩岸學校進行學術合作交流計畫件數", "與國外及兩岸學校進行學術合作交流計畫金額" };
				//           return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//          string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AREA", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
				//};
				//          return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
				SirdInternationalAndCorssStraitSeminarParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdInternationalAndCorssStraitSeminarParameterRequest>(Parameter);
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
            IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterCard = FilterAction(Parameter);
            SirdIndustryCooperativeResearchProjectCardModel card = (from filterdata in FilterCard
                                                                    group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, } into TourCard
                                                                    select new SirdIndustryCooperativeResearchProjectCardModel()
                                                            {
                                                                Year = TourCard.Key.YEAR,
                                                                        Total = TourCard.Sum(x => x.D_6_COUNT),
                                                                Definition = "",
                                                                ParameterRequest = jsonParameter,
                                                                ControllerName = this.ControllerName,
                                                                ActionName = "TourFilter"
                                                            }).SingleOrDefault();
            return PartialView("_PartialSirdIndustryCooperativeResearchProjectCard", card);
        }

        public IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterAction(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());
            if (Param.UniversityId != null && Param.UniversityId.Length > 0)
                FilterDate = FilterDate.Where(x => x.UNIVERSITY_KEY.Equals(Param.UniversityKey));
            return FilterDate;
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdInternationalAndCorssStraitSeminarViewModel> FilterDate = FilterAction(Parameter);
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

            //SirdIndustryCooperativeResearchProjectParameterRequest IndustryCooperativeResearchProject = new SirdIndustryCooperativeResearchProjectParameterRequest();
            //List<string> universitylist = new List<string>();
            //universitylist.Add(Param.UniversityKey);
            //IndustryCooperativeResearchProject.UniversityList = universitylist.ToArray();

            //FormModel.FilterParameters = ParameterTranslate.Serialize(IndustryCooperativeResearchProject);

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

            FormModel.Entity = new SirdInternationalAndCorssStraitSeminarViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}