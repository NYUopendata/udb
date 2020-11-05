using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPublicFinanceRatioService : ReadOnlyReportService<AccountingPublicFinanceRatioViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW>, IAccountingPublicFinanceRatioService
    {
        public AccountingPublicFinanceRatioService(
            IAccountingPublicFinanceRatio accountingPublicFinanceRatio
            , AccountingPublicFinanceRatioDefinitionCollection accountingPublicFinanceRatioDefinitionCollection
            ) : base(accountingPublicFinanceRatio, accountingPublicFinanceRatioDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] { FormName, "年度","設立別", "學校類別", "學校統計處代碼", "基金名稱", "學雜費收入占總收入比率(%)(財務結構，註1)"
                ,"負債占總資產比率(%)(財務結構允當性)","速動比率(%)(短期償債能力)","營運活動淨現金流量占流動負債比率(%)(指學校營運產生的主要收支現金賸餘，用以償還流動負債之能力)"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "TOTALINCOME_RATE", "DEBTS_RATE", "QUICK_RATE", "CASHFLOW_RATE" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPublicFinanceRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPublicFinanceRatioParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPublicFinanceRatioParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPublicFinanceRatioViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "TotalRevenueRatio",Total=m.Sum(x => double.Parse(x.TOTALINCOME_RATE.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "DebtRatio",Total=m.Sum(x => double.Parse(x.DEBTS_RATE.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "QuickRatio",Total=m.Sum(x => double.Parse(x.QUICK_RATE.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "CashFlowRatio",Total=m.Sum(x => double.Parse(x.CASHFLOW_RATE.ToString())) },
                }).ToList();
            AccountingPublicFinanceRatioCardModel card = new AccountingPublicFinanceRatioCardModel(sumList, objectId);
            card.ReportName = "財務相關比率";
            card.UnitOfMeasurement = "%";
            card.IsFiscalYear = true;
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("TotalRevenueRatio")), objectId, "學雜費收入占總收入比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("DebtRatio")), objectId, "負債占總資產比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("QuickRatio")), objectId, "速動比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("CashFlowRatio")), objectId, "營運活動淨現金流量占流動負債比率", "%");
            return card;
        }
    }
}