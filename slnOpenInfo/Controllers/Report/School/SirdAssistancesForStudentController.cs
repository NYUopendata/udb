using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.School
{
    public class SirdAssistancesForStudentController : ReportBaseController<SirdAssistancesForStudentViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW, ISirdAssistancesForStudent>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdAssistancesForStudentController()
            : this(new SirdAssistancesForStudentService())
        {
        }

        public SirdAssistancesForStudentController(SirdAssistancesForStudentService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdAssistancesForStudent"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdAssistancesForStudentList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdAssistancesForStudentFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }

        public override string FormName
        {
            //get { return "校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName
                //        ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //        , "在學學生數-小計"
                //        , "在學學生數-男"
                //        , "在學學生數-女"
                //        , "獲弱勢學生助學計畫補助之受惠學生人數-小計"
                //        , "獲弱勢學生助學計畫補助之受惠學生人數-男"
                //        , "獲弱勢學生助學計畫補助之受惠學生人數-女"
                //        , "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率"
                //     };
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT" };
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

            FormModel.Entity = new SirdAssistancesForStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}