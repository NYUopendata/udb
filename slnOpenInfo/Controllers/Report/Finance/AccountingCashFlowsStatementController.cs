using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingCashFlowsStatementController : ReportBaseController<AccountingCashFlowsStatementViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingCashFlowsStatementController(IAccountingCashFlowsStatementService accountingCashFlowsStatementService)
            : base(new ReadOnlyAppReportService<AccountingCashFlowsStatementViewModel>(accountingCashFlowsStatementService)
                  , new StatCardAppService<AccountingCashFlowsStatementViewModel>(accountingCashFlowsStatementService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingCashFlowsStatement";

        public override string DisplayForm => "_PartialAccountingCashFlowsStatementList";

        public override string FilterForm => "_PartialAccountingCashFlowsStatementFilter";

        public override string RptType => "財務類";

        public override string CardForm => "_PartialAccountingCashFlowsStatementCard";

        public override Result Initial(FormDataRequest Parameter)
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