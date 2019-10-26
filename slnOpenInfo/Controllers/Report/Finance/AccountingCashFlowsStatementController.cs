using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingCashFlowsStatementController : ReportBaseController<AccountingCashFlowsStatementViewModel>
    {
        private readonly IAccountingCashFlowsStatementService _accountingCashFlowsStatementService;

        // GET: StatUniversityRegistrationRateStatistics
        public AccountingCashFlowsStatementController(
            IAccountingCashFlowsStatementService accountingCashFlowsStatementService
            , IReadOnlyAppService<AccountingCashFlowsStatementViewModel> readOnlyReportService
            , IStatCardAppService<AccountingCashFlowsStatementViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingCashFlowsStatementViewModel> formModel
            , AccountingCashFlowsStatementDefinitionCollection accountingCashFlowsStatementDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            _accountingCashFlowsStatementService = accountingCashFlowsStatementService;
            FormModel.ControllerName = "AccountingCashFlowsStatement";
            FormModel.DisplayForm = "_PartialAccountingCashFlowsStatementList";
            FormModel.FilterForm = "_PartialAccountingCashFlowsStatementFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingCashFlowsStatementDefinitionCollection;
        }

        public override string CardForm => "_PartialAccountingCashFlowsStatementCard";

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

            FormModel.Entity = new AccountingCashFlowsStatementViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}