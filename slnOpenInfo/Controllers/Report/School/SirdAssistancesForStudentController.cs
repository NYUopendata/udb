using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.School
{
    public class SirdAssistancesForStudentController : ReportBaseController<SirdAssistancesForStudentViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdAssistancesForStudentController(
            ISirdAssistancesForStudentService sirdAssistancesForStudentService
            , IReadOnlyAppService<SirdAssistancesForStudentViewModel> readOnlyReportService
            , IStatCardAppService<SirdAssistancesForStudentViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdAssistancesForStudent";

        public override string DisplayForm => "_PartialSirdAssistancesForStudentList";

        public override string FilterForm => "_PartialSirdAssistancesForStudentFilter";

        public override string RptType => "校務類";

        public override string CardForm => "_PartialSirdAssistancesForStudentCard";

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
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdAssistancesForStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}