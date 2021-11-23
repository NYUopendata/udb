using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityPartTimeStipendSituationController : ReportBaseController<SirdUniversityPartTimeStipendSituationViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityPartTimeStipendSituationController(
            ISirdUniversityPartTimeStipendSituationService statUniversityRegistrationRateService
            , IReadOnlyAppService<SirdUniversityPartTimeStipendSituationViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityPartTimeStipendSituationViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityPartTimeStipendSituationViewModel> formModel
            , SirdUniversityPartTimeStipendSituationDefinitionCollection DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityPartTimeStipendSituation";
            FormModel.DisplayForm = "_PartialSirdUniversityPartTimeStipendSituationList";
            FormModel.FilterForm = "_PartialSirdUniversityPartTimeStipendSituationFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = DefinitionCollection;
        }

        public override string CardForm => string.Empty;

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
            ViewBag.StipendsCategoryList = SystemComboBoxList.GetStipendsTypeList();
            ViewBag.StipendsTypeList = SystemComboBoxList.GetStipendsMethodList();

            FormModel.Entity = new SirdUniversityPartTimeStipendSituationViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}