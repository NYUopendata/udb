using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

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

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                            , "統計說明"
        //                                            , "一、年度：係指學校決算經費之【年度】，國立學校會計年度，於每年1月1日開始，至同年12月31日止。"
        //                                            , "二、設立別：係指【國立】大學校院等分類。"
        //                                            , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "四、基金名稱：係指【基金名稱】。"
        //                                            , "五、學雜費收入占總收入比率(%)："
        //                                            ,"學雜費收入占總收入比率＝學雜費收入／總收入 "
        //                                            ,"說明：學校收入來源中，仰賴學雜費收入之比率，比率愈高顯示學校越易受學生招生情形，影響整體收入。"
        //                                            , "六、負債占總資產比率(%)："
        //                                            ,"負債占總資產比率＝（負債總額－應付代管資產）／（資產總額－代管資產淨額）"
        //                                            ,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
        //                                            ,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
        //                                            , "七、速動比率(%)："
        //                                            ,"速動比率＝（流動資產－存貨－預付款項）／流動負債"
        //                                            ,"說明：分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期債權人較有保障。"
        //                                            , "八、營運活動淨現金流量占流動負債比率(%)："
        //                                            ,"營運活動淨現金占流動負債比率＝營運活動淨現金流量／流動負債 "
        //                                            ,"說明：現金是所有流動資產中流動性最高之科目，此比率是用於分析學校以營運業務產生現金賸餘償還流動負債之能力高低。該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或融資活動現金挹注。"
        //                                            ,"九、備註："
        //                                            ,"1.  (註1)學雜費收入無須扣除學雜費減免。"
        //                                            ,"2.  財務比率分析皆含附設實驗國民小學之數據。本表不包括臺北市立大學資訊。"
        //                                            ,"3.  國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。"
        //                                            ,"十、資料由【教育部會計處】提供；國立以學校每年4月30日前，由行政院院編決算資料為基礎，經教育部彙整後公告。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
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
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("TotalRevenueRatio")), objectId, "學雜費收入占總收入比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("DebtRatio")), objectId, "負債占總資產比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("QuickRatio")), objectId, "速動比率", "%");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("CashFlowRatio")), objectId, "營運活動淨現金流量占流動負債比率", "%");
            return card;
        }
    }
}