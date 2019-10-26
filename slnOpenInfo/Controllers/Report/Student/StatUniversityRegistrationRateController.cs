using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class StatUniversityRegistrationRateController : ReportBaseController<StatUniversityRegistrationRateViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatUniversityRegistrationRateController(
            IStatUniversityRegistrationRateService statUniversityRegistrationRateService
            , IReadOnlyAppService<StatUniversityRegistrationRateViewModel> readOnlyReportService
            , IStatCardAppService<StatUniversityRegistrationRateViewModel> statCardAppService
            , IReadOnlyReportModel<StatUniversityRegistrationRateViewModel> formModel
            , StatUniversityRegistrationRateDefinitionCollection statUniversityRegistrationRateDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "StatUniversityRegistrationRate";
            FormModel.DisplayForm = "_PartialStatUniversityRegistrationRateList";
            FormModel.FilterForm = "_PartialStatUniversityRegistrationRateFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = statUniversityRegistrationRateDefinitionCollection;
        }

        public override string CardForm => "_PartialStatUniversityRegistrationRateCard";

        public override IResult Initial(FormDataRequest Parameter)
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