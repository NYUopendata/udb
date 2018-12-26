using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Finance.OpenData;
using IP_Web.Service.Finance.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenData.Helpers;
using IP_Web.Service.System;
using System.Globalization;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceUrlController : ReportBaseController<AccountingFinanceUrlViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, IAccountingFinanceUrl>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateFinanceUrlController()
            : this(new AccountingPrivateFinanceUrlService())
        {
        }

        public AccountingPrivateFinanceUrlController(AccountingPrivateFinanceUrlService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPrivateFinanceUrl";

        public override string DisplayForm => "_PartialAccountingPrivateFinanceUrlList";

        public override string FilterForm => "_PartialAccountingPrivateFinanceUrlFilter";

        public override string RptType => "財務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

        public override IEnumerable<AccountingFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            Bible b = new Bible();
            ViewBag.UpdateTime = b.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            AccountingWebService AccountingWeb = new AccountingWebService();

            var query = (from a in AccountingWeb.GetAll()
                         orderby a.TRX_DATE descending
                         select a.TRX_DATE).First().ToString();

            DateTime datetime = DateTime.Parse(query);
            TaiwanCalendar cal = new TaiwanCalendar();

            query = (String.Format(" {0}年{1}月{2}日", cal.GetYear(datetime), datetime.Month, datetime.Day));

            ViewBag.UpdateTime = query;

            FormModel.Entity = new AccountingFinanceUrlViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}