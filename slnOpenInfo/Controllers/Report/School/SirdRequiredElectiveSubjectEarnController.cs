using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.School;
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


namespace OpenData.Controllers.Report.School
{
    public class SirdRequiredElectiveSubjectEarnController : FilterBaseController<SirdRequiredElectiveSubjectEarnViewModel, OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, ISirdRequiredElectiveSubjectEarn>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRequiredElectiveSubjectEarnController()
            : this(new SirdRequiredElectiveSubjectEarnService())
        {

        }
        public SirdRequiredElectiveSubjectEarnController(SirdRequiredElectiveSubjectEarnService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdRequiredElectiveSubjectEarn"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdRequiredElectiveSubjectEarnList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdRequiredElectiveSubjectEarnFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }
        public override string FormName
        {
			//get { return "校2. 日間學士班以下專業必、選修實際開設學分數-「以系(所)」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//學期	設立別	學校類別	學校名稱	系所名稱	學制班別	專業必修實際開設學分數	專業選修實際開設學分數
				//string[] sheet_header =  {this.FormName,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼","系所名稱","學制班別"
				//        ,"專業必修實際開設學分數","專業選修實際開設學分數"
				//};
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID","ISCED_NAME","SYSTEM_NAME"
				//        , "EARN_01", "EARN_02"
				//};
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdRequiredElectiveSubjectEarnViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRequiredElectiveSubjectEarnParameterRequest parameters = ParameterTranslate.Deserialize<SirdRequiredElectiveSubjectEarnParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));

                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData;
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

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));



            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdRequiredElectiveSubjectEarnViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}