using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Research
{
    public class SirdRegularTeacherSurveyProjectFundsController : ReportBaseController<SirdRegularTeacherSurveyProjectFundsViewModel, OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW, ISirdRegularTeacherSurveyProjectFunds>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRegularTeacherSurveyProjectFundsController()
            : this(new SirdRegularTeacherSurveyProjectFundsService())
        {
        }

        public SirdRegularTeacherSurveyProjectFundsController(SirdRegularTeacherSurveyProjectFundsService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdRegularTeacherSurveyProjectFunds"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdRegularTeacherSurveyProjectFundsList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdRegularTeacherSurveyProjectFundsFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }

        public override string FormName
        {
            //get { return "研5.專任教師獲資助「學術研究」計畫經費及其每師平均承接金額-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數", "學校承接「學術研究」計畫經費(單位：元)-小計", "學校承接「學術研究」計畫經費(單位：元)-政府部門資助"
                //    , "學校承接「學術研究」計畫經費(單位：元)-企業部門資助", "學校承接「學術研究」計畫經費(單位：元)-其他單位資助","學校承接「學術研究」計畫經費(單位：元)-學校自籌經費","專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費(單位：元)","專任教師每師平均-承接學校自籌補助學術研究計畫經費(單位：元)" };
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                // ,[Teacher_Count] ,[Detials_Total] ,[Gov_Total] ,[Ent_Total] ,[Other_Total] ,[Sch_Dollar] ,[Geo_Each_Teacher],[S_Each_Teacher]
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Teacher_Count", "Detials_Total", "Gov_Total", "Ent_Total", "Other_Total", "Sch_Dollar", "Geo_Each_Teacher", "S_Each_Teacher" };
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

            FormModel.Entity = new SirdRegularTeacherSurveyProjectFundsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}