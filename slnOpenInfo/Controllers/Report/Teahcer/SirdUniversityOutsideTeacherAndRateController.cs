using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityOutsideTeacherAndRateController : ReportBaseController<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW, ISirdUniversityOutsideTeacherAndRate>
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
            //get { return "教16-2. 專任研究人員及博士後研究人員表-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國家(地區)區域別", "各等級 專任研究人員數-研究員", "各等級 專任研究人員數-副研究員", "各等級 專任研究人員數-助理研究員", "各等級 專任研究人員數-研究助理", "博士後研究人員數" };

                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AREA","D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdUniversityOutsideTeacherAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}