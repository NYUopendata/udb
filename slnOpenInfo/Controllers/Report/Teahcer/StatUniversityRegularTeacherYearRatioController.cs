using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Teahcer
{
    public class StatUniversityRegularTeacherYearRatioController : ReportBaseController<StatUniversityRegularTeacherYearRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, IStatUniversityRegularTeacherYearRatio>
    {
        public StatUniversityRegularTeacherYearRatioController()
            : this(new StatUniversityRegularTeacherYearRatioService())
        {
        }

        public StatUniversityRegularTeacherYearRatioController(StatUniversityRegularTeacherYearRatioService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatUniversityRegularTeacherYearRatio"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatUniversityRegularTeacherYearRatioList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatUniversityRegularTeacherYearRatioFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }

        public override string FormName
        {
            //get { return "教6.近3年專任教師數增減比率-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //        ,"專任教師數106學年度", "專任教師數105學年度" , "專任教師數104學年度",  "專任教師數103學年度"
                //         ,"專任教師增減比率(%) 106學年度", "專任教師增減比率(%) 105學年度" , "專任教師增減比率(%) 104學年度"

                //};
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                //                          ,"CURRENT_TEACHER_COUNT","NEARLY_1_TEACHER_COUNT","NEARLY_2_TEACHER_COUNT","NEARLY_3_TEACHER_COUNT"
                //                          ,"CURRENT_GROWTH_RATE","NEARLY_1_GROWTH_RATE","NEARLY_2_GROWTH_RATE"
                //                       };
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

            FormModel.Entity = new StatUniversityRegularTeacherYearRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}