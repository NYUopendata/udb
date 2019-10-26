using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityStudentOutsideSchoolTrainingController : ReportBaseController<SirdUniversityStudentOutsideSchoolTrainingViewModel>
    {
        public SirdUniversityStudentOutsideSchoolTrainingController(
            ISirdUniversityStudentOutsideSchoolTrainingService sirdUniversityStudentOutsideSchoolTrainingService
            , IReadOnlyAppService<SirdUniversityStudentOutsideSchoolTrainingViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdUniversityStudentOutsideSchoolTrainingViewModel> formModel
            , SirdUniversityStudentOutsideSchoolTrainingDefinitionCollection sirdUniversityStudentOutsideSchoolTrainingDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityStudentOutsideSchoolTraining";
            FormModel.DisplayForm = "_PartialSirdUniversityStudentOutsideSchoolTrainingList";
            FormModel.FilterForm = "_PartialSirdUniversityStudentOutsideSchoolTrainingFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdUniversityStudentOutsideSchoolTrainingDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdUniversityStudentOutsideSchoolTrainingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}