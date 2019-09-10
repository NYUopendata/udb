using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Service.Report;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceUrlController : ReportBaseController<AccountingFinanceUrlViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        private IAccountingPrivateFinanceUrlService FinanceUrl;

        public AccountingPrivateFinanceUrlController(IAccountingPrivateFinanceUrlService accountingFinanceUrlService)
            : base(new ReadOnlyAppReportService<AccountingFinanceUrlViewModel>(accountingFinanceUrlService))
        {
            FinanceUrl = accountingFinanceUrlService;
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPrivateFinanceUrl";

        public override string DisplayForm => "_PartialAccountingPrivateFinanceUrlList";

        public override string FilterForm => "_PartialAccountingPrivateFinanceUrlFilter";

        public override string RptType => "財務類";
        public override string CardForm => string.Empty;

        public override IEnumerable<AccountingFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            ViewBag.UpdateTime = FinanceUrl.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();
            ViewBag.UpdateTime = FinanceUrl.GetFinUrlUpdateTime();

            FormModel.Entity = new AccountingFinanceUrlViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}