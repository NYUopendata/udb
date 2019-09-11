using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateCashFlowsStatementService : ReadOnlyReportService<AccountingCashFlowsStatementViewModel, OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW>, IAccountingPrivateCashFlowsStatementService
    {
        public AccountingPrivateCashFlowsStatementService() : base(new AccountingCashFlowsStatement())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、私立學校可用現金："
                                                      , "1.  私立學校決算之【可用資金】，係指學校短期內可自由運用之資金，參考國立大學校務基金管理及監督辦法第10條第2項規定，可用資金指現金(含銀行存款)加上短期可變現資產及扣除短期須償還負債之合計數。"
                                                      , "2.	私立學校可用資金計算公式如下："
                                                      , "	現金及銀行存款(A)"
                                                      , "	加：短期可變現資產（B＝1+2）"
                                                      , "流動金融資產（1）"
                                                      , "應收款項淨額（2）"
                                                      , "	減：短期須償還負債（C＝3-4+5+6）"
                                                      , "		流動負債（3）"
                                                      , "	  預收款項（4）"
                                                      , "		  存入保證金（5）"
                                                      , "		應付退休及離職金（6）"
                                                      , "	　＝可用資金（D＝A＋B－C）"

                                                      , "六、私立學校本學年現金增減情形："
                                                      , "1.  私立學校決算之【本學年現金增減情形】，係指學校於1個學年度內，透過營運活動、投資活動及融資活動而產生之現金(包含銀行存款)流入及流出之淨額。"
                                                      , "(1) 營運活動淨現金流入(出)：指學校透過校務活動產生之經常門現金收入與支出及非屬投資或融資活動所產生之現金流入及流出之淨額。營運活動現金淨流入為學校資金結餘之主要來源，係衡量學校在不借助外部融資來源下，學校營運產生之現金流量足以償還借款、維持營運能力、及進行新投資之指標。"
                                                      , "(2) 投資活動淨現金流入(出)：指學校取得和處分固定資產、附屬機構投資及其他非屬約當現金項目之投資活動等，所產生之現金流入及流出之淨額。該等現金流量代表學校為獲得能產生未來效益及現金流量之資源而支出的程度。"
                                                      , "(3) 融資活動淨現金流入(出)：指學校債務之規模及債務組成項目發生變動，所產生之現金流入及流出之淨額。"
                                                      , "(4) 匯率變動影響數：指外幣現金餘額按期末結帳匯率換算成新台幣，大於按外幣收付當時匯率或當期加權平均匯率換算成新台幣之收支差額者(107.12首次新增)。"
                                                      , "七、資料閱讀說明 ： "
                                                      , "1.  短期可用資金如為負值，表示學校短期內無可自由運用之資金，學校如有投資活動（如：購置固定資產）與融資活動（如：償還債務）之資金需求，須仰賴未來各學年度營運活動所產生之現金結餘或附屬機構盈餘撥充學校基金以支應校務營運所需，如上開資金不足以挹注，學校恐須處分固定資產或透過舉借債務等方式因應。"
                                                      , "2.  本學年現金（含銀行存款）增減情形小計數如為負值，表示學校該學年度營運活動所產生之淨現金，不足以支應該學年度之投資活動（如：購置固定資產）與融資活動（如：償還債務）所需，須仰賴學校歷年滾存之現金支應，又上開資訊僅表達學校ㄧ個學年度之現金增減情形，如該校當學年度有興建或處分不動產、增加附屬機構投資或舉借債務等，皆會使現金異常增減，爰應參酌歷年資料作綜合評估。"
                                                      , "3.  學校單項財務指標欠佳，並不表示學校整體財務狀況異常，仍應配合學校歷年財務報表之資訊及非財務資訊（如：註冊率）作綜合判斷。"
                                                      ,"八、備註：105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。"
                                                      , "九、資料來源  ：  資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)"
                , "私立學校營運活動淨現金流入(出)(單位：千元)", "私立學校投資活動淨現金流入(出)(單位：千元)"
                    , "私立學校融資活動淨現金流入(出)(單位：千元)", "私立學校匯率變動影響數(107新增)(單位：千元)", "私立學校小計(單位：千元)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "AVAILABLE_FUNDS", "BUSINESS", "INVESTMENT", "FINANCING", "REMITTANCE_SPREAD", "TOTAL" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingCashFlowsStatementViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingCashFlowsStatementParameterRequest parameters = ParameterTranslate.Deserialize<AccountingCashFlowsStatementParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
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

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<AccountingCashFlowsStatementViewModel> FilterCard = FilterExecuting(Parameter, false);
            PrivateAccountingCashFlowsStatementCardModel card = new PrivateAccountingCashFlowsStatementCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { university_id = x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                            select new PrivateAccountingCashFlowsStatementCardModel()
                            {
                                Year = filterdata.YEAR,
                                AvailableFunds = filterdata.AVAILABLE_FUNDS,
                                Definition = "",
                            }).SingleOrDefault();

                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "千元";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<AccountingCashFlowsStatementViewModel> source)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.AVAILABLE_FUNDS.ToString()))
                }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}