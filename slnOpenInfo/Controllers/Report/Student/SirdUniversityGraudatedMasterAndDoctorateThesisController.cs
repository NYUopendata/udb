using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityGraudatedMasterAndDoctorateThesisController : ReportBaseController<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>
    {
        private readonly ISirdUniversityGraudatedMasterAndDoctorateThesisService _sirdFreshmanSourceService;

        public SirdUniversityGraudatedMasterAndDoctorateThesisController(
            ISirdCollegeGrandPeopleService sirdFreshmanSourceService
            , IReadOnlyAppService<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel> formModel
            , SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection sirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection
            )
          : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityGraudatedMasterAndDoctorateThesis";
            FormModel.DisplayForm = "_PartialSirdUniversityGraudatedMasterAndDoctorateThesisList";
            FormModel.FilterForm = "_PartialSirdUniversityGraudatedMasterAndDoctorateThesisFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemOverBachelor()
                         .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdUniversityGraudatedMasterAndDoctorateThesisViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}