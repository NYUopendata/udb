using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinancialStatusController : ReportBaseController<AccountingPrivateFinancialStatusViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateFinancialStatusController()
             : base(new ReadOnlyAppReportService<AccountingPrivateFinancialStatusViewModel>(new AccountingPrivateFinancialStatusService()))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPrivateFinancialStatus";

        public override string DisplayForm => "_PartialAccountingPrivateFinancialStatusList";

        public override string FilterForm => "_PartialAccountingPrivateFinancialStatusFilter";

        public override string RptType => "財務類";

        public override string CardForm => string.Empty;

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
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateFinancialStatusViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}