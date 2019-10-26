using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPublicFinancialStatusFollowUpController : ReportBaseController<AccountingPublicFinancialStatusFollowUpViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPublicFinancialStatusFollowUpController(
            IAccountingPublicFinancialStatusFollowUpService accountingPublicFinancialStatusFollowUpService
            , IReadOnlyAppService<AccountingPublicFinancialStatusFollowUpViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPublicFinancialStatusFollowUpViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPublicFinancialStatusFollowUpViewModel> formModel
            , AccountingPublicFinancialStatusFollowUpDefinitionCollection accountingPublicFinancialStatusFollowUpDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "AccountingPublicFinancialStatusFollowUp";
            FormModel.DisplayForm = "_PartialAccountingPublicFinancialStatusFollowUpList";
            FormModel.FilterForm = "_PartialAccountingPublicFinancialStatusFollowUpFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPublicFinancialStatusFollowUpDefinitionCollection;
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
            ViewBag.universityList = DropDownList.GetPublicUniversityList();

            FormModel.Entity = new AccountingPublicFinancialStatusFollowUpViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}