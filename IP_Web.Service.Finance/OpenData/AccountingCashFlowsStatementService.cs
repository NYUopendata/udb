using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseInterface;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.PageParameter;
using IP_Web.Service.Finance.OpenData.ToruCard;
using IP_Web.Service.Finance.OpenData.ViewModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingCashFlowsStatementService : FilterService<AccountingCashFlowsStatementViewModel, OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, AccountingCashFlowsStatement>, IAccountingCashFlowsStatementService
    {
        public AccountingCashFlowsStatementService()
            : this(new AccountingCashFlowsStatement())
        {
        }

        public AccountingCashFlowsStatementService(AccountingCashFlowsStatement obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、年度：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【國立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、國立學校可用現金"
                                                      , "1.  國立學校決算之【可用資金】，係指學校短期內可自由運用之資金，依國立大學校務基金管理及監督辦法第10條第2項規定，可用資金指現金(含銀行存款)加上短期可變現資產及扣除短期須償還負債之合計數。"
                                                      , "2.	國立學校可用資金計算公式如下："
                                                      , "現金及定存(A=1+2+3)"
                                                      , "現金(1)"
                                                      , "存款期間三個月以上，一年內到期之定期存款(2)"
                                                      , "存款期間一年以上到期之定期存款(3)"
                                                      , "加：短期可變現資產（B＝4+5+6+7）"
                                                      , "流動金融資產（4）"
                                                      , "流動金融資產屬存款期間三個月以上，一年內到期之定期存款(5)"
                                                      , "應收款項淨額（6）"
                                                      , "短期貸墊款（7）"
                                                      , "減：短期須償還負債（C＝8+9+10+11+12-13）"
                                                      , "流動負債（8）"
                                                      , "流動負債屬指定用途捐贈款已提撥準備金(9)"
                                                      , "存入保證金（10）"
                                                      , "應付保管款（11）"
                                                      , "暫收及待結轉帳項（12）"
                                                      , "暫收及待結轉帳項屬指定用途捐贈款已提撥準備金(13)"
                                                      , "減：資本門補助計畫尚未執行數（D）"
                                                      , "＝可用資金（E=A+B-C-D）"

                                                      , "六、國立學校本年度現金增減情形： "
                                                      , "1.  國立學校決算之【本年度現金增減情形】，係指學校於1個年度內，透過業務活動、投資活動及融資活動而產生之現金及約當現金數流入和流出之總量。"
                                                      , "(1) 業務活動之淨現金流入(出)：指投資、融資活動及匯率影響以外，列入本期收支計算之交易及其他事項所產生之現金及約當現金（包括現金及自投資日起三個月內到期或清償之債權證券）之流入與流出。"
                                                      , "(2) 投資活動之淨現金流入(出)：指取得及處分約當現金以外之流動金融資產、長期投資、固定資產、遞耗資產、無形資產、非業務資產、什項資產、待整理資產，及減少約當現金以外之長期應收款、遞延費用，所產生之現金流入流出。"
                                                      , "(3) 融資活動之淨現金流入(出)：指增加及減少債務、其他負債、基金、公積，填補短絀，所產生之現金流入與流出。"
                                                      , "(4) 匯率變動影響數：指外幣現金餘額按期末結帳匯率換算成新台幣，大於按外幣收付當時匯率或當期加權平均匯率換算成新台幣之收支差額者(107.12首次新增)。"
                                                      , "七、資料閱讀說明 ："
                                                      , "1.  可用資金較低之學校，表示學校用以支應經常性支出(如：教學成本、人事費用、水電費等各項支出)與工程款項之資金較不充裕，學校如有投資活動（如：興建工程）等之資金需求，上開資金又不足以挹注時，恐須處分固定資產或透過舉借債務等方式因應。"
                                                      , "2.  本年度現金（含銀行存款）增減情形小計數如果為負值，表示學校該年度營運活動及融資活動所產生之淨現金，不足以支應該學年度之投資活動（如：購置固定資產）所需，須仰賴學校歷年滾存之現金支應，又上開資訊僅表達學校ㄧ個年度之現金增減情形，如該校當年度有興建或處分不動產等，皆會使現金異常增減，爰應參酌歷年資料作綜合評估。"
                                                      , "3.  學校單項財務指標欠佳，並不表示學校整體財務狀況異常，仍應配合學校歷年財務報表之資訊及非財務資訊（如：註冊率）作綜合判斷。"
                                                      , "八、備註："
                                                      , "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
                                                      ,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。"
                                                      , "3.  本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"
                                                      , "九、資料來源 ：資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、年度：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【國立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、國立學校可用現金"
                                                      , "1.  國立學校決算之【可用資金】，係指學校短期內可自由運用之資金，依國立大學校務基金管理及監督辦法第10條第2項規定，可用資金指現金(含銀行存款)加上短期可變現資產及扣除短期須償還負債之合計數。"
                                                      , "2.  國立學校可用資金計算公式如下："
                                                      , "現金(A)"
                                                      , "加：短期可變現資產（B＝1+2+3）"
                                                      , "流動金融資產（1）"
                                                      , "應收款項淨額（2）"
                                                      , "短期貸墊款（3）"
                                                      , "減：短期須償還負債（C＝4-5+6+7+8）"
                                                      , "流動負債（4）"
                                                      , "預收收入屬指定經常門支出捐贈款已提撥準備金之部（5）"
                                                      , "存入保證金（6）"
                                                      , "應付保管款（7）"
                                                      , "暫收及待結轉帳項（8）"
                                                      , "＝可用資金（D＝A＋B－C）	"
                                                      , "六、國立學校本年度現金增減情形： "
                                                      , "1.  國立學校決算之【本年度現金增減情形】，係指學校於1個年度內，透過業務活動、投資活動及融資活動而產生之現金及約當現金數流入和流出之總量。"
                                                      , "(1) 業務活動之淨現金流入(出)：指投資、融資活動及匯率影響以外，列入本期收支計算之交易及其他事項所產生之現金及約當現金（包括現金及自投資日起三個月內到期或清償之債權證券）之流入與流出。"
                                                      , "(2) 投資活動之淨現金流入(出)：指取得及處分約當現金以外之流動金融資產、長期投資、固定資產、遞耗資產、無形資產、非業務資產、什項資產、待整理資產，及減少約當現金以外之長期應收款、遞延費用，所產生之現金流入流出。"
                                                      , "(3) 融資活動之淨現金流入(出)：指增加及減少債務、其他負債、基金、公積，填補短絀，所產生之現金流入與流出。"
                                                      , "七、資料閱讀說明 ："
                                                      , "1.  可用資金較低之學校，表示學校用以支應經常性支出(如：教學成本、人事費用、水電費等各項支出)與工程款項之資金較不充裕，學校如有投資活動（如：興建工程）等之資金需求，上開資金又不足以挹注時，恐須處分固定資產或透過舉借債務等方式因應。"
                                                      , "2.  本年度現金（含銀行存款）增減情形小計數如果為負值，表示學校該年度營運活動及融資活動所產生之淨現金，不足以支應該學年度之投資活動（如：購置固定資產）所需，須仰賴學校歷年滾存之現金支應，又上開資訊僅表達學校ㄧ個年度之現金增減情形，如該校當年度有興建或處分不動產等，皆會使現金異常增減，爰應參酌歷年資料作綜合評估。"
                                                      , "3.  學校單項財務指標欠佳，並不表示學校整體財務狀況異常，仍應配合學校歷年財務報表之資訊及非財務資訊（如：註冊率）作綜合判斷。"
                                                      , "八、備註："
                                                      , "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
                                                      , "2.  本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"
                                                      , "九、資料來源 ：資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國立學校可用資金(單位：千元)", "業務活動之淨現金流入(出)(單位：千元)", "投資活動之淨現金流入(出)(單位：千元)"
                    , "融資活動之淨現金流入(出)(單位：千元)", "匯率變動影響數(107新增)(單位：千元)", "小計(單位：千元)" };

                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國立學校可用資金(單位：千元)", "業務活動之淨現金流入(出)(單位：千元)", "投資活動之淨現金流入(出)(單位：千元)"
                    , "融資活動之淨現金流入(出)(單位：千元)", "小計(單位：千元)" };

                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_10_COUNT", "D_9_COUNT" };
                return columnList;
            }
            else
            {
                string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
                return columnList;
            }
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財1-1.國立學校可用資金、本年度現金增減情形-以「校」統計";
        }

        private AccountingCashFlowsStatementParameterRequest parameters;

        public override IEnumerable<AccountingCashFlowsStatementViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingCashFlowsStatementViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = JsonConvert.DeserializeObject<AccountingCashFlowsStatementParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                {
                    try
                    {
                        if (HttpContext.Current.User.Identity.IsAuthenticated)
                            FilterData = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N"));
                    }
                    catch (HttpException)
                    {
                    }
                }
                FilterData = FilterData.Where(x => x.BUILD_TYPE_ID.Equals("Public"));
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            else
                FilterData = FilterData.Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<AccountingCashFlowsStatementViewModel> FilterCard = FilterExecuting(Parameter);
            AccountingCashFlowsStatementCardModel card = new AccountingCashFlowsStatementCardModel();
            if (FilterCard.Select(x => new { university_id = x.UNIVERSITY_ID }).Distinct().Count() > 1)
            {
                card.IsCombine = false;
            }
            else
            {
                card = (from filterdata in FilterCard
                        where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                        select new AccountingCashFlowsStatementCardModel()
                        {
                            Year = filterdata.YEAR,
                            AvailableFunds = filterdata.D_5_COUNT,
                            Definition = "",
                        }).SingleOrDefault();

                card.IsCombine = true;
            }
            return card;
        }
    }
}