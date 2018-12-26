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
        public override string ControllerName => "StatSchoolBuildingsAndArea";

        public override string DisplayForm => "_PartialStatSchoolBuildingsAndAreaList";

        public override string FilterForm => "_PartialStatSchoolBuildingsAndAreaFilter";

        public override string RptType => "校務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => throw new NotImplementedException();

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