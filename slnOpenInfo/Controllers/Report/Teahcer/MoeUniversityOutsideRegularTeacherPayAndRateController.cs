using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Teahcer
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateController : ReportBaseController<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoeUniversityOutsideRegularTeacherPayAndRateController(
            IMoeUniversityOutsideRegularTeacherPayAndRateService moeUniversityOutsideRegularTeacherPayAndRateService
            , IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> readOnlyReportService
            , IStatCardAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "MoeUniversityOutsideRegularTeacherPayAndRate";

        public override string DisplayForm => "_PartialMoeUniversityOutsideRegularTeacherPayAndRateList";

        public override string FilterForm => "_PartialMoeUniversityOutsideRegularTeacherPayAndRateFilter";

        public override string RptType => "教職類";

        public override string CardForm => "_PartialSirdUniversityOutsideTeacherAndRateCard";

        [ValidateAntiForgeryToken]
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

            FormModel.Entity = new MoeUniversityOutsideRegularTeacherPayAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}