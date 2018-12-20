using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData;
using OpenData.Models.ComBoBoxList;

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

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = SystemComboBoxList.GetGenderList();

            FormModel.Entity = new SirdProlongedStudyStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}