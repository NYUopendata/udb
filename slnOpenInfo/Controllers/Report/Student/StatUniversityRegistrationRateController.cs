using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class StatUniversityRegistrationRateController : ReportBaseController<StatUniversityRegistrationRateViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatUniversityRegistrationRateController(IStatUniversityRegistrationRateService statUniversityRegistrationRateService)
            : base(new ReadOnlyAppReportService<StatUniversityRegistrationRateViewModel>(statUniversityRegistrationRateService)
                   , new StatCardAppService<StatUniversityRegistrationRateViewModel>(statUniversityRegistrationRateService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StatUniversityRegistrationRate";

        public override string DisplayForm => "_PartialStatUniversityRegistrationRateList";

        public override string FilterForm => "_PartialStatUniversityRegistrationRateFilter";

        public override string RptType => "學生類";

        public override string CardForm => "_PartialStatUniversityRegistrationRateCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new StatUniversityRegistrationRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}