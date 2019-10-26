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
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class SirdStudySituationInterscholasticController : ReportBaseController<SirdStudySituationInterscholasticViewModel>
    {
        // GET: StatForeignStudentStatistics
        public SirdStudySituationInterscholasticController(
            ISirdStudySituationInterscholasticService sirdStudySituationInterscholasticService
            , IReadOnlyAppService<SirdStudySituationInterscholasticViewModel> readOnlyReportService
            , IStatCardAppService<SirdStudySituationInterscholasticViewModel> statCardAppService
            , IReadOnlyReportModel<SirdStudySituationInterscholasticViewModel> formModel
            , SirdStudySituationInterscholasticDefinitionCollection sirdStudySituationInterscholasticDefinitionCollection)
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdStudySituationInterscholastic";
            FormModel.DisplayForm = "_PartialSirdStudySituationInterscholasticList";
            FormModel.FilterForm = "_PartialSirdStudySituationInterscholasticFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdStudySituationInterscholasticDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdStudySituationInterscholasticCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdStudySituationInterscholasticViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}