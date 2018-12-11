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
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityStudentOutsideSchoolTrainingController : ReportBaseController<SirdUniversityStudentOutsideSchoolTrainingViewModel, OPENDATA_S_SIRD_UNIVERSITY_STUDENT_OUTSIDE_SCHOOL_TRAINING_REPORT_VIEW, ISirdUniversityStudentOutsideSchoolTraining>
    {

        public SirdUniversityStudentOutsideSchoolTrainingController()
            : this(new SirdUniversityStudentOutsideSchoolTrainingService())
        {
            
        }
        public SirdUniversityStudentOutsideSchoolTrainingController(SirdUniversityStudentOutsideSchoolTrainingService service)
            : base(service)
        {
            
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdUniversityStudentOutsideSchoolTraining"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdUniversityStudentOutsideSchoolTrainingList"; }
        }
        
        public override string FilterForm
        {
            get { return "_PartialSirdUniversityStudentOutsideSchoolTrainingFilter"; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }
                
        public override string FormName
        {
            //get { return "學16.在學學生參與競賽、論文出版等成效-以「系(所)」統計"; }            
            get {
                //return Service.ExportSheetFormName(User.Identity.IsAuthenticated);
                //在controller執行時，取得HttpContext.Request的資料：
                //FilterBaseController的OnActionExecuted()執行ViewData["IsAuthenticated"] = HttpContext.Request.IsAuthenticated;
                return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));
            }
        }
        public override string[] SheetHeader
        {
            get
            {
				//string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "在學學生數小計"
				//    , "在學學生數男", "在學學生數女" };
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
				//        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
       

        public override Result Initial(FormDataRequest Parameter)
        {            
            Result InitialResult = new Result();
            
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Tech","Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x=>x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME}).ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            
            FormModel.Entity = new SirdUniversityStudentOutsideSchoolTrainingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}