using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Service.Interface;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIndustryCooperativeResearchProjectCaseController : ReportBaseController<SirdIndustryCooperativeResearchProjectCaseViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIndustryCooperativeResearchProjectCaseController(
            ISirdIndustryCooperativeResearchProjectCase SirdIndustryCooperativeResearchProjectCase
            , IReadOnlyAppService<SirdIndustryCooperativeResearchProjectCaseViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectCaseViewModel> formModel
            //, SirdIndustryCooperativeResearchProjectCaseDefinitionCollection moeTuitionsFeesWavierDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdIndustryCooperativeResearchProjectCase";
            FormModel.DisplayForm = "_PartialSirdIndustryCooperativeResearchProjectCaseList";
            FormModel.FilterForm = "_PartialSirdIndustryCooperativeResearchProjectCaseFilter";
            FormModel.RptType = "研究類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => string.Empty;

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

            FormModel.Entity = new SirdIndustryCooperativeResearchProjectCaseViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}