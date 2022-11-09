using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityPartTimeTeacherEmploymentSituationController : ReportBaseController<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityPartTimeTeacherEmploymentSituationController(
            ISirdUniversityPartTimeTeacherEmploymentSituationService SirdUniversityPartTimeTeacherEmploymentSituationService
            , IReadOnlyAppService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityPartTimeTeacherEmploymentSituationViewModel> formModel
            , SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection sirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityPartTimeTeacherEmploymentSituation";
            FormModel.DisplayForm = "_PartialSirdUniversityPartTimeTeacherEmploymentSituationList";
            FormModel.FilterForm = "_PartialSirdUniversityPartTimeTeacherEmploymentSituationFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();

            FormModel.Entity = new SirdUniversityPartTimeTeacherEmploymentSituationViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}