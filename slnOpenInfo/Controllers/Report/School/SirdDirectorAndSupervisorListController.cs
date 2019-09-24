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
    public class SirdDirectorAndSupervisorListController : ReportBaseController<SirdDirectorAndSupervisorListViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdDirectorAndSupervisorListController(
            ISirdDirectorAndSupervisorListService sirdDirectorAndSupervisorListService
            , IReadOnlyAppService<SirdDirectorAndSupervisorListViewModel> readOnlyReportService
            , IStatCardAppService<SirdDirectorAndSupervisorListViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdDirectorAndSupervisorList";

        public override string DisplayForm => "_PartialSirdDirectorAndSupervisorListList";

        public override string FilterForm => "_PartialSirdDirectorAndSupervisorListFilter";

        public override string RptType => "校務類";

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //   var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();
            ViewBag.TypeList = DropDownList.GetTypeList();

            FormModel.Entity = new SirdDirectorAndSupervisorListViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}