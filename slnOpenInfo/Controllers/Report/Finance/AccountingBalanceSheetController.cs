using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingBalanceSheetController : ReportBaseController<AccountingBalanceSheetViewModel>
    {
        private readonly IAccountingBalanceSheetService _accountingBalanceSheetService;

        // GET: StatUniversityRegistrationRateStatistics
        public AccountingBalanceSheetController(
            IAccountingBalanceSheetService accountingBalanceSheetService
                        , IReadOnlyAppService<AccountingBalanceSheetViewModel> readOnlyReportService
            , IStatCardAppService<AccountingBalanceSheetViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
            _accountingBalanceSheetService = accountingBalanceSheetService;
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingBalanceSheet";

        public override string DisplayForm => "_PartialAccountingBalanceSheetList";

        public override string FilterForm => "_PartialAccountingBalanceSheetFilter";

        public override string RptType => "財務類";

        public override string CardForm => "_PartialAccountingBalanceSheetCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///            ViewBag.universityList = DropDownList.GetUniversityList();
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPublicUniversityList();

            FormModel.Entity = new AccountingBalanceSheetViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}