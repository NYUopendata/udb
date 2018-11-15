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

namespace OpenData.Controllers.Report.Student
{
    public class StatUniversityDropOutStudentController : FilterBaseController<StatUniversityDropOutStudentViewModel, OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, IStatUniversityDropOutStudent>
    {

        public StatUniversityDropOutStudentController()
            : this(new StatUniversityDropOutStudentService())
        {

        }
        public StatUniversityDropOutStudentController(StatUniversityDropOutStudentService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatUniversityDropOutStudent"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatUniversityDropOutStudentList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatUniversityDropOutStudentFilter"; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }
        public override string FormName
        {
			//get { return "學14-2.退學人數-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
     //           string[] sheet_header =  {this.FormName,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別", "性別", "在學學生數"
     //             , "退學人數小計"
     //               ,"因學業成績退學人數","因操行成績退學人數","因志趣不合退學人數"
     //               ,"因逾期未註冊退學人數","因休學逾期未復學退學人數","因懷孕退學人數"
     //               ,"因育嬰退學人數","因病退學人數","因工作需求退學人數"
					//,"因經濟困難退學人數","因生涯規劃退學人數"
					//,"其他退學人數" };
     //           return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
       //         string[] columnList = {"YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
       //                 , "HEIP_SYSTEM_NAME", "GENDER_NAME"
       //                 , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
       //                  , "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT"
						 //,"D_19_COUNT","D_20_COUNT"
						 //, "D_18_COUNT"};
       //         return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<StatUniversityDropOutStudentViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatUniversityDropOutStudentViewModel> FilterData = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll(x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatDropOutStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatDropOutStudentParameterRequest>(Parameter);
				if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
					FilterData = MemoryCache.Cache.Get(string.Format("{0}-{1}", "Audit", this.FormName), () => Service.GetAll(x => x.ACTIVE.Equals("N")));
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
				if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
					FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
				if (parameters.Gender != null && parameters.Gender.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Gender.Contains(x.GENDER_ID));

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

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();


            var genderList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "GENDER")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("GENDER")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME");

            FormModel.Entity = new StatUniversityDropOutStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}