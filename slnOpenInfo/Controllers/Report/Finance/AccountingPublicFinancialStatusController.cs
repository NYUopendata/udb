using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Finance.OpenData;
using IP_Web.Service.Finance.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPublicFinancialStatusController : ReportBaseController<AccountingPublicFinancialStatusViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_REPORT_VIEW, IAccountingPublicFinancialStatus>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPublicFinancialStatusController()
            : this(new AccountingPublicFinancialStatusService())
        {
        }

        public AccountingPublicFinancialStatusController(AccountingPublicFinancialStatusService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPublicFinancialStatus";

        public override string DisplayForm => "_PartialAccountingPublicFinancialStatusList";

        public override string FilterForm => "_PartialAccountingPublicFinancialStatusFilter";

        public override string RptType => "財務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPublicUniversityList();

            FormModel.Entity = new AccountingPublicFinancialStatusViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}