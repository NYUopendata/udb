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
    public class AccountingPrivateCashFlowsStatementController : ReportBaseController<AccountingPrivateCashFlowsStatementViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateCashFlowsStatementController(
            IAccountingPrivateCashFlowsStatementService accountingCashFlowsStatementService
          , IReadOnlyAppService<AccountingPrivateCashFlowsStatementViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPrivateCashFlowsStatementViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPrivateCashFlowsStatementViewModel> formModel
            , AccountingPrivateCashFlowsStatementDefinitionCollection accountingPrivateCashFlowsStatementDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "AccountingPrivateCashFlowsStatement";
            FormModel.DisplayForm = "_PartialAccountingPrivateCashFlowsStatementList";
            FormModel.FilterForm = "_PartialAccountingPrivateCashFlowsStatementFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPrivateCashFlowsStatementDefinitionCollection;
        }

        public override string CardForm => "_PartialPrivateAccountingCashFlowsStatementCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            //ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");

            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();

            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateCashFlowsStatementViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}