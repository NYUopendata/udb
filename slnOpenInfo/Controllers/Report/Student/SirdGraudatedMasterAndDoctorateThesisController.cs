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
    public class SirdGraudatedMasterAndDoctorateThesisController : ReportBaseController<SirdGraudatedMasterAndDoctorateThesisViewModel>
    {
        private readonly ISirdGraudatedMasterAndDoctorateThesisService _sirdFreshmanSourceService;

        public SirdGraudatedMasterAndDoctorateThesisController(
            ISirdCollegeGrandPeopleService sirdFreshmanSourceService
            , IReadOnlyAppService<SirdGraudatedMasterAndDoctorateThesisViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdGraudatedMasterAndDoctorateThesisViewModel> formModel
            , SirdGraudatedMasterAndDoctorateThesisDefinitionCollection sirdGraudatedMasterAndDoctorateThesisDefinitionCollection
            )
          : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdGraudatedMasterAndDoctorateThesis";
            FormModel.DisplayForm = "_PartialSirdGraudatedMasterAndDoctorateThesisList";
            FormModel.FilterForm = "_PartialSirdGraudatedMasterAndDoctorateThesisFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdGraudatedMasterAndDoctorateThesisDefinitionCollection;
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

            FormModel.Entity = new SirdGraudatedMasterAndDoctorateThesisViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}