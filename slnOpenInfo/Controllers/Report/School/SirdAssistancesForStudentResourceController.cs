using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.School
{
    public class SirdAssistancesForStudentResourceController : ReportBaseController<SirdAssistancesForStudentResourceViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdAssistancesForStudentResourceController(
            ISirdAssistancesForStudentResourceService sirdAssistancesForStudentResourceService
            , IReadOnlyAppService<SirdAssistancesForStudentResourceViewModel> readOnlyReportService
            , IStatCardAppService<SirdAssistancesForStudentResourceViewModel> statCardAppService
            , IReadOnlyReportModel<SirdAssistancesForStudentResourceViewModel> formModel
            , SirdAssistancesForStudentResourceDefinitionCollection sirdAssistancesForStudentResourceDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdAssistancesForStudentResource";
            FormModel.DisplayForm = "_PartialSirdAssistancesForStudentResourceList";
            FormModel.FilterForm = "_PartialSirdAssistancesForStudentResourceFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = sirdAssistancesForStudentResourceDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdAssistancesForStudentResourceCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdAssistancesForStudentResourceViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}