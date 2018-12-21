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
    public class StatUniversityPartTimeTeacherController : ReportBaseController<StatUniversityPartTimeTeacherViewModel, OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, IStatUniversityPartTimeTeacher>
    {
        public StatUniversityPartTimeTeacherController()
            : this(new StatUniversityPartTimeTeacherService())
        {
        }

        public StatUniversityPartTimeTeacherController(StatUniversityPartTimeTeacherService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatUniversityPartTimeTeacher"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatUniversityPartTimeTeacherList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatUniversityPartTimeTeacherFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }

        public override string FormName
        {
            //get { return "教2-2.兼任教師數-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //        , "教師總數", "教師總數男" , "教師總數女"
                //        , "教授男","教授女","副教授男","副教授女","助理教授男","助理教授女","講師男","講師女","其他教師男","其他教師女"
                //        ,"兼任助理教授以上總人數","兼任助理教授以上總人數男","兼任助理教授以上總人數女"
                //        ,"兼任講師以上總人數","兼任講師以上總人數男","兼任講師以上總人數女"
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
                //                          ,"D_5_COUNT","D_6_COUNT","D_7_COUNT"
                //                          ,"D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT","D_14_COUNT","D_15_COUNT","D_16_COUNT","D_17_COUNT"
                //                          ,"D_18_COUNT","D_19_COUNT","D_20_COUNT"
                //                          ,"D_21_COUNT","D_22_COUNT","D_23_COUNT"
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

            FormModel.Entity = new StatUniversityPartTimeTeacherViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}