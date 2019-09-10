using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.School
{
    public class MoeTuitionsFeesWavierController : ReportBaseController<MoeTuitionsFeesWavierViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoeTuitionsFeesWavierController(IMoeTuitionsFeesWavierService moeTuitionsFeesWavierService)
              : base(new ReadOnlyAppReportService<MoeTuitionsFeesWavierViewModel>(moeTuitionsFeesWavierService)
                    , new StatCardAppService<MoeTuitionsFeesWavierViewModel>(moeTuitionsFeesWavierService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "MoeTuitionsFeesWavier";

        public override string DisplayForm => "_PartialMoeTuitionsFeesWavierList";

        public override string FilterForm => "_PartialMoeTuitionsFeesWavierFilter";

        public override string RptType => "校務類";

        public override string CardForm => "_PartialMoeTuitionsFeesWavierCard";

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

            FormModel.Entity = new MoeTuitionsFeesWavierViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}