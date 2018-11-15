using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Extension.Pagination;
using System.Collections;
using System.Text.RegularExpressions;
using IP_Web.ReportBase.ActionFilter;
using System.Web.Script.Serialization;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using OpenData.Models.ViewModel;
using OpenData.Models.PageParameter.Student;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using Newtonsoft.Json;
using OpenData.Models.CardModel.Student;

namespace OpenData.Controllers.Report.Student
{
    public class SirdProlongedStudyStudentController : FilterBaseController<SirdProlongedStudyStudentViewModel, OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, ISirdProlongedStudyStudent>
    {

        public SirdProlongedStudyStudentController()
            : this(new SirdProlongedStudyStudentService())
        {

        }
        public SirdProlongedStudyStudentController(SirdProlongedStudyStudentService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdProlongedStudyStudent"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdProlongedStudyStudentList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdProlongedStudyStudentFilter"; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }
        public override string FormName
        {
			//get { return "學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
     //           string[] sheet_header =  {
     //               this.FormName,"學年度"/*,"學期"*/, "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
     //               , "申請延長修業年限因素之學生人數-小計"
     //               ,"申請延長修業年限因素之學生人數-因畢業學分未修滿因素"                    
     //               ,"申請延長修業年限因素之學生人數-因未通過畢業門檻(條件)因素"
     //               ,"申請延長修業年限因素之學生人數-因修讀雙主修因素"
     //               ,"申請延長修業年限因素之學生人數-因修讀輔系因素"
     //               ,"申請延長修業年限因素之學生人數-因修讀跨校學位因素"
     //               ,"申請延長修業年限因素之學生人數-因出國學習因素"
					//,"申請延長修業年限因素之學生人數-因修讀教育學程(學分學程)因素"
					//,"申請延長修業年限因素之學生人數-其他因素"};
     //           return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "Year"/*,"Semester"*/, "University_Kind", "University_Type","University_ID", "University_Name"
                //        ,"Department_ID", "Department_Name", "System_Name", "Gender"
                //        , "Factor_count", "Factor1", "Factor2", "Factor3", "Factor4", "Factor5"
                //         , "Factor6", "Factor8", "Factor7"
                //};
                //return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<SirdProlongedStudyStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdProlongedStudyStudentViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdProlongedStudyStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdProlongedStudyStudentParameterRequest>(Parameter);
				if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
					FilterData = MemoryCache.Cache.Get(string.Format("{0}-{1}", "Audit", this.FormName), () => Service.GetAll(x => x.ACTIVE.Equals("N")));
				if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.Year.ToString()));
           
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.Department_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    FilterData = FilterData.Where(x => x.Department_Name.Contains(parameters.DepartmentName));
                    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                    //List<string> strArray = new List<string>();
                    //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
                    //while (stringArray.MoveNext())
                    //{
                    //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                    //    string strregexmatch = "{1,1}|\n";
                    //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                    //}
                    //string regexparameter = string.Join("|", strArray.ToArray());
                    //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                    //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                    //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                    //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                }
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Gender.Contains(x.Gender_ID));

                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;

				

			}
            return FilterData;
        }

        ////[ChildActionOnly]
        //public ActionResult TourCard(string Parameter)
        //{
        //    TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
        //    Param.PageNumber = base.DefaultPageNumber;
        //    Param.PageSize = base.DefaultPageSize;
        //    string jsonParameter = JsonConvert.SerializeObject(Param);
        //    IEnumerable<StatDropOutStudentViewModel> FilterCard = FilterAction(Parameter);
        //    List<StatDropOutStudentCardModel> card = (from filterdata in FilterCard
        //                                              group filterdata by new { filterdata.YEAR, filterdata.SEMESTER, filterdata.UNIVERSITY_KEY, } into TourCard
        //                                              select new StatDropOutStudentCardModel()
        //                                              {
        //                                                  Year = TourCard.Key.YEAR,
        //                                                  Semester = TourCard.Key.SEMESTER == 1 ? "上" : "下",
        //                                                  Total = TourCard.Sum(x => x.D_8_COUNT),
        //                                                  Definition = "",
        //                                                  ParameterRequest = jsonParameter,
        //                                                  ControllerName = this.ControllerName,
        //                                                  ActionName = "TourFilter"
        //                                              }).OrderBy(x => x.Year).OrderBy(x => x.Semester).ToList();
        //    return PartialView("_PartialStatDropOutStudentCard", card);
        //}

        //public IEnumerable<StatDropOutStudentViewModel> FilterAction(string Parameter)
        //{
        //    TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
        //    IEnumerable<StatDropOutStudentViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());
        //    if (Param.UniversityId != null && Param.UniversityId.Length > 0)
        //        FilterDate = FilterDate.Where(x => x.UNIVERSITY_KEY.Equals(Param.UniversityKey));
        //    if (Param.IscedId != null && Param.IscedId.Length > 0 && Param.IscedId != "N")
        //        FilterDate = FilterDate.Where(x => x.ISCED_ID.StartsWith(Param.IscedId));
        //    if (Param.EduSystemId != null && Param.EduSystemId.Length > 0 && Param.EduSystemId != "N")
        //        FilterDate = FilterDate.Where(x => Param.EduSystemId.Contains(x.HEIP_SYSTEM_ID));
        //    return FilterDate;
        //}

        //public ActionResult TourFilter(string Parameter)
        //{
        //    TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);

        //    IEnumerable<StatDropOutStudentViewModel> FilterDate = FilterAction(Parameter);

        //    FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
        //    FormModel.PageNumber = Param.PageNumber;
        //    FormModel.PageSize = Param.PageSize;
        //    ViewData["AREA_ID"] = Param.AreaId == null ? "N" : Param.AreaId;
        //    ViewData["AREA_NAME"] = Param.AreaName == null ? "N" : Param.AreaName;
        //    ViewData["UNIVERSITY_KEY"] = Param.UniversityKey;
        //    ViewData["UNIVERSITY_ID"] = Param.UniversityId;
        //    ViewData["UNIVERSITY_NAME"] = Param.UniversityName;
        //    ViewData["ISCED_ID"] = Param.IscedId == null ? "N" : Param.IscedId;
        //    ViewData["ISCED_NAME"] = Param.IscedName == null ? "N" : Param.IscedName;
        //    ViewData["EDU_SYSTEM_ID"] = Param.EduSystemId == null ? "N" : Param.EduSystemId;
        //    ViewData["EDU_SYSTEM_NAME"] = Param.EduSystemName == null ? "N" : Param.EduSystemName;

        //    //StatSuspendStudentParameterRequest SuspendStudent = new StatSuspendStudentParameterRequest();
        //    //List<string> universitylist = new List<string>();
        //    //universitylist.Add(Param.UniversityKey);
        //    //SuspendStudent.UniversityList = universitylist.ToArray();

        //    //List<string> iscedlist = new List<string>();
        //    //iscedlist.Add(Param.IscedId);
        //    //SuspendStudent.IscedId = iscedlist.ToArray();

        //    //List<string> edusystemlist = new List<string>();
        //    //iscedlist.Add(Param.EduSystemId);
        //    //SuspendStudent.EduSystem = edusystemlist.ToArray();


        //    //FormModel.FilterParameters = ParameterTranslate.Serialize(SuspendStudent);

        //    return View("TourReportBasePage", FormModel);
        //}

        //public ActionResult TourRead(FormDataRequest Parameter)
        //{
        //    try
        //    {
        //        if (!string.IsNullOrEmpty(Parameter.FilterParameters))
        //            FormModel.DataList = FilterAction(Parameter.FilterParameters).AsPagination(Parameter.PageNumber, Parameter.PageSize);
        //        if (Parameter.PageSize == 0)
        //            Parameter.PageSize = DefaultPageSize;
        //        if (FormModel.DataList == null)
        //        {

        //            FormModel.DataList = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll()).AsPagination(Parameter.PageNumber, Parameter.PageSize);
        //            //FormModel.DataList = Service.GetAll().AsPagination(_PageIndex);
        //        }
        //        FormModel.PageNumber = Parameter.PageNumber;
        //        FormModel.PageSize = Parameter.PageSize;
        //        //FormModel.DataList = Service.GetAll().AsPagination(Parameter.PageNumber, Parameter.PageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
        //    }
        //    return PartialView(FormModel.DisplayForm, FormModel);
        //}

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

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x=> !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));


            var genderList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "GENDER")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("GENDER")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME");

            FormModel.Entity = new SirdProlongedStudyStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}