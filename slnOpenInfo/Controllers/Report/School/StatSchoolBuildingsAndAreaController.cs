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
    public class StatSchoolBuildingsAndAreaController : ReportBaseController<StatSchoolBuildingsAndAreaViewModel, OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW, IStatSchoolBuildingsAndArea>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatSchoolBuildingsAndAreaController()
            : this(new StatSchoolBuildingsAndAreaService())
        {
        }

        public StatSchoolBuildingsAndAreaController(StatSchoolBuildingsAndAreaService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatSchoolBuildingsAndArea"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatSchoolBuildingsAndAreaList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatSchoolBuildingsAndAreaFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }

        public override string FormName
        {
            //get { return "校7.校舍及校地面積-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //        ,"縣市別"
                //        ,"校舍總樓地板面積","校地面積總計"
                //        ,"可使用校地小計","可使用校地校舍基地","可使用校地露天運動場地","可使用校地其他校地"
                //        ,"無法使用校地"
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
                //        , "D_5_COUNT", "D_6_COUNT"
                //        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                //        , "D_11_COUNT"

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

            FormModel.Entity = new StatSchoolBuildingsAndAreaViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}