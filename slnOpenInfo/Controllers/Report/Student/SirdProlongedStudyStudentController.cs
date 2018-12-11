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
    public class SirdProlongedStudyStudentController : ReportBaseController<SirdProlongedStudyStudentViewModel, OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, ISirdProlongedStudyStudent>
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