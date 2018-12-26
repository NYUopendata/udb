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
        public override string ControllerName => "SirdAssistancesForStudent";

        public override string DisplayForm => "_PartialSirdAssistancesForStudentList";

        public override string FilterForm => "_PartialSirdAssistancesForStudentFilter";

        public override string RptType => "校務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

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