using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingFinanceUrlController : ReportBaseController<AccountingPublicFinanceUrlViewModel>
    {
        public AccountingFinanceUrlController(
            IAccountingFinanceUrlService accountingFinanceUrlService
            , IReadOnlyAppService<AccountingPublicFinanceUrlViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPublicFinanceUrlViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPublicFinanceUrlViewModel> formModel
            , AccountingFinanceUrlDefinitionCollection accountingFinanceUrlDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "AccountingFinanceUrl";
            FormModel.DisplayForm = "_PartialAccountingFinanceUrlList";
            FormModel.FilterForm = "_PartialAccountingFinanceUrlFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingFinanceUrlDefinitionCollection;
        }

        public override string CardForm => "_PartialAccountingFinanceUrlCard";

        public override IEnumerable<AccountingPublicFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            //ViewBag.UpdateTime = FinanceUrl.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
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