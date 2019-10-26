using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.School
{
    public class StatAccommodationStatusController : ReportBaseController<StatAccommodationStatusViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatAccommodationStatusController(
            IStatAccommodationStatusService statAccommodationStatusService
            , IReadOnlyAppService<StatAccommodationStatusViewModel> readOnlyReportService
            , IStatCardAppService<StatAccommodationStatusViewModel> statCardAppService
            , IReadOnlyReportModel<StatAccommodationStatusViewModel> formModel
            , StatAccommodationStatusDefinitionCollection statAccommodationStatusDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "StatAccommodationStatus";
            FormModel.DisplayForm = "_PartialStatAccommodationStatusList";
            FormModel.FilterForm = "_PartialStatAccommodationStatusFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = statAccommodationStatusDefinitionCollection;
        }

        public override string CardForm => "_PartialStatAccommodationStatusCard";

        public override IResult Initial(FormDataRequest Parameter)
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

            FormModel.Entity = new StatAccommodationStatusViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}