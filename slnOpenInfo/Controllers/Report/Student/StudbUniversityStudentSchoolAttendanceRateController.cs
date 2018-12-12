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
using OpenData.Models.CardModel.Student;
using Newtonsoft.Json;
using OpenData.Models.PageParameter;
using OpenData.Models.ComBoBoxList;

namespace OpenData.Controllers.Report.Student
{
    public class StudbUniversityStudentSchoolAttendanceRateController : ReportBaseController<StudbUniversityStudentSchoolAttendanceRateViewModel, OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW, IStudbUniversityStudentSchoolAttendanceRate>
    {

        public StudbUniversityStudentSchoolAttendanceRateController()
            : this(new StudbUniversityStudentSchoolAttendanceRateService())
        {

        }
        public StudbUniversityStudentSchoolAttendanceRateController(StudbUniversityStudentSchoolAttendanceRateService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StudbUniversityStudentSchoolAttendanceRate"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStudbUniversityStudentSchoolAttendanceRateList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStudbUniversityStudentSchoolAttendanceRateFilter"; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }
        public override string FormName
        {			
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {             
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {              
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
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

            var allowedUniversityType = new[] { "Reg", "Tech","Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemAllList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();



            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StudbUniversityStudentSchoolAttendanceRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}