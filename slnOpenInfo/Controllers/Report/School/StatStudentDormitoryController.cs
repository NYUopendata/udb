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
    public class StatStudentDormitoryController : ReportBaseController<StatStudentDormitoryViewModel, OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, IStatStudentDormitory>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatStudentDormitoryController()
            : this(new StatStudentDormitoryService())
        {
        }

        public StatStudentDormitoryController(StatStudentDormitoryService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatStudentDormitory"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatStudentDormitoryList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatStudentDormitoryFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }

        public override string FormName
        {
            //get { return "校8.學生宿舍床位數及其比率-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","縣市別"
                //        ,"申請學校宿舍人數(A)","學生實際住宿情形-自有宿舍住宿人數-小計(B)","學生實際住宿情形-自有宿舍住宿人數-男","學生實際住宿情形-自有宿舍住宿人數-女"
                //        ,"學生實際住宿情形-學校租賃宿舍住宿人數-小計(C)","學生實際住宿情形-學校租賃宿舍住宿人數-男","學生實際住宿情形-學校租賃宿舍住宿人數-女"
                //        ,"學校提供住宿之比率D=(B+C)/A"
                //};
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                //        ,"CITY"
                //        , "NUMBER_OF_APPLICANTS", "OWNERS_RESIDENCE_TOTAL"
                //        , "OWNERS_RESIDENCE_MALE", "OWNERS_RESIDENCE_FEMALE", "RENT_RESIDENCE_TOTAL", "RENT_RESIDENCE_MALE"
                //        , "RENT_RESIDENCE_FEMALE", "RESIDENCE_PERCENT"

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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new StatStudentDormitoryViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}