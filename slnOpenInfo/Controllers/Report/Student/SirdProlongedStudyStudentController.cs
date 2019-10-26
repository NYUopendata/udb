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
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdProlongedStudyStudentController : ReportBaseController<SirdProlongedStudyStudentViewModel>
    {
        public SirdProlongedStudyStudentController(
            ISirdProlongedStudyStudentService sirdProlongedStudyStudentService
            , IReadOnlyAppService<SirdProlongedStudyStudentViewModel> readOnlyReportService
            , IStatCardAppService<SirdProlongedStudyStudentViewModel> statCardAppService
            , IReadOnlyReportModel<SirdProlongedStudyStudentViewModel> formModel
            , SirdProlongedStudyStudentDefinitionCollection sirdProlongedStudyStudentDefinitionCollection

            )
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdProlongedStudyStudent";
            FormModel.DisplayForm = "_PartialSirdProlongedStudyStudentList";
            FormModel.FilterForm = "_PartialSirdProlongedStudyStudentFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdProlongedStudyStudentDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdProlongedStudyStudentCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.Year).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = SystemComboBoxList.GetGenderList();

            FormModel.Entity = new SirdProlongedStudyStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}