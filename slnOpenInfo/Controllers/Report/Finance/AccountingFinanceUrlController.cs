using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingFinanceUrlController : ReportBaseController<AccountingPublicFinanceUrlViewModel>
    {
        public AccountingFinanceUrlController(
            IAccountingFinanceUrlService accountingFinanceUrlService
            , IReadOnlyAppService<AccountingPublicFinanceUrlViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPublicFinanceUrlViewModel> statCardAppService)
             : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingFinanceUrl";

        public override string DisplayForm => "_PartialAccountingFinanceUrlList";

        public override string FilterForm => "_PartialAccountingFinanceUrlFilter";

        public override string RptType => "財務類";

        public override string CardForm => "_PartialAccountingFinanceUrlCard";

        public override IEnumerable<AccountingPublicFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            //ViewBag.UpdateTime = FinanceUrl.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPublicUniversityList();
            //ViewBag.UpdateTime = FinanceUrl.GetFinUrlUpdateTime();

            FormModel.Entity = new AccountingPublicFinanceUrlViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}