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
    public class AccountingPrivateBalanceOfPaymentsController : ReportBaseController<AccountingPrivateBalanceOfPaymentsViewModel, OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, IAccountingPrivateBalanceOfPayments>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateBalanceOfPaymentsController()
            : this(new AccountingPrivateBalanceOfPaymentsService())
        {
        }

        public AccountingPrivateBalanceOfPaymentsController(AccountingPrivateBalanceOfPaymentsService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateBalanceOfPayments"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateBalanceOfPaymentsList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateBalanceOfPaymentsFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
            //get { return "財2-10.私立學校收支餘絀情形表-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "收支餘絀情形(單位：千元)各項收入", "收支餘絀情形(單位：千元)各項支出", "收支餘絀情形(單位：千元)本期餘絀"
                //	 };
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
                //return columnList;
                return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
            }
        }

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

            FormModel.Entity = new AccountingPrivateBalanceOfPaymentsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}