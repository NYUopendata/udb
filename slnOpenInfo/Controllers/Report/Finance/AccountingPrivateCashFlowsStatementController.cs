using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateCashFlowsStatementController : ReportBaseController<AccountingCashFlowsStatementViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateCashFlowsStatementController(IAccountingPrivateCashFlowsStatementService accountingCashFlowsStatementService)
             : base(new ReadOnlyAppReportService<AccountingCashFlowsStatementViewModel>(accountingCashFlowsStatementService)
                   , new StatCardAppService<AccountingCashFlowsStatementViewModel>(accountingCashFlowsStatementService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPrivateCashFlowsStatement";

        public override string DisplayForm => "_PartialAccountingPrivateCashFlowsStatementList";

        public override string FilterForm => "_PartialAccountingPrivateCashFlowsStatementFilter";

        public override string RptType => "財務類";
        public override string CardForm => "_PartialPrivateAccountingCashFlowsStatementCard";

        public override Result Initial(FormDataRequest Parameter)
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

            FormModel.Entity = new AccountingCashFlowsStatementViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}