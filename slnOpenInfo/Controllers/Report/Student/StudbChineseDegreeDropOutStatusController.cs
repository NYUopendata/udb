using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class StudbChineseDegreeDropOutStatusController : ReportBaseController<StudbChineseDegreeDropOutStatusViewModel>
    {
        public StudbChineseDegreeDropOutStatusController(
            IStudbChineseDegreeDropOutStatusService studbChineseDegreeDropOutStatusService
            , IReadOnlyAppService<StudbChineseDegreeDropOutStatusViewModel> readOnlyReportService
            , IReadOnlyReportModel<StudbChineseDegreeDropOutStatusViewModel> formModel
            , StudbChineseDegreeDropOutStatusDefinitionCollection studbChineseDegreeDropOutStatusDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "StudbChineseDegreeDropOutStatus";
            FormModel.DisplayForm = "_PartialStudbChineseDegreeDropOutStatusList";
            FormModel.FilterForm = "_PartialStudbChineseDegreeDropOutStatusFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = studbChineseDegreeDropOutStatusDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemUnderBachelorOfDayList()
               .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = SystemComboBoxList.GetGenderList();

            FormModel.Entity = new StudbChineseDegreeDropOutStatusViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}