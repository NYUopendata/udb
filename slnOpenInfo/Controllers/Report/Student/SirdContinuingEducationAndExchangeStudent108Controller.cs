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
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class SirdContinuingEducationAndExchangeStudent108Controller : ReportBaseController<SirdContinuingEducationAndExchangeStudentViewModel>
    {
        private readonly ISirdContinuingEducationAndExchangeStudent108Service _sirdContinuingEducationAndExchangeStudentService;

        public SirdContinuingEducationAndExchangeStudent108Controller(
            ISirdContinuingEducationAndExchangeStudent108Service sirdContinuingEducationAndExchangeStudentService
            , IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel> readOnlyReportService
            , IStatCardAppService<SirdContinuingEducationAndExchangeStudentViewModel> statCardAppService
            , IReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel> formModel
            , SirdContinuingEducationAndExchangeStudent108DefinitionCollection sirdContinuingEducationAndExchangeStudentDefinition
            )
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdContinuingEducationAndExchangeStudent108";
            FormModel.DisplayForm = "_PartialSirdContinuingEducationAndExchangeStudent108List";
            FormModel.FilterForm = "_PartialSirdContinuingEducationAndExchangeStudentFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdContinuingEducationAndExchangeStudentDefinition;
        }

        public override string CardForm => "_PartialSirdContinuingEducationAndExchangeStudentCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T"));

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.AreaNationList = SystemComboBoxList.GetAreaNationList();

            FormModel.Entity = new SirdContinuingEducationAndExchangeStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}