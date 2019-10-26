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
    public class StatUniversityForeignGraduateStudentController : ReportBaseController<StatUniversityForeignGraduateStudentViewModel>
    {
        public StatUniversityForeignGraduateStudentController(
            IStatUniversityForeignGraduateStudentService statUniversityForeignGraduateStudentService
            , IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel> readOnlyReportService
            , IReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel> formModel
            , StatUniversityForeignGraduateStudentDefinitionCollection statUniversityForeignGraduateStudentDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "StatUniversityForeignGraduateStudent";
            FormModel.DisplayForm = "_PartialStatUniversityForeignGraduateStudentList";
            FormModel.FilterForm = "_PartialStatUniversityForeignGraduateStudentFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = statUniversityForeignGraduateStudentDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemOfDayList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatUniversityForeignGraduateStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}