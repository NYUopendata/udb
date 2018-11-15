using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseInterface;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingCashFlowsStatementService : ServiceBase<AccountingCashFlowsStatementViewModel, OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, AccountingCashFlowsStatement>, IAccountingCashFlowsStatementService
    {
        public AccountingCashFlowsStatementService()
            : this(new AccountingCashFlowsStatement())
        {

        }
        public AccountingCashFlowsStatementService(AccountingCashFlowsStatement obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingCashFlowsStatementViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingCashFlowsStatementViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingCashFlowsStatementViewModel> resultTable = new List<ViewModel.AccountingCashFlowsStatementViewModel>();
            
        //        using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingCashFlowsStatementReportViewModel"))
        //        {
        //            var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW.Where(whereCondition)
        //                         select new AccountingCashFlowsStatementViewModel()
        //                         {
        //                             YEAR = opendataStudent.YEAR,
        //                             YEAR_TYPE = opendataStudent.YEAR_TYPE,
        //                             UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                             UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                             BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                             UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                             BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                             UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                             UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                             D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                             D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                             D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                             D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                             D_9_COUNT = opendataStudent.D_9_COUNT.Value,
        //                             ACTIVE = opendataStudent.ACTIVE
        //                         })
        //                         .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //            resultTable = query.ToList();
        //            db.Dispose();
        //    }
        //    return resultTable.ToList();
        //}

        //public override List<AccountingCashFlowsStatementViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingCashFlowsStatementViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingCashFlowsStatementViewModel GetSingle(string pk)
        {
            AccountingCashFlowsStatementViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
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

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國立學校可用資金(單位：千元)", "業務活動之淨現金流入(出)(單位：千元)", "投資活動之淨現金流入(出)(單位：千元)"
					, "融資活動之淨現金流入(出)(單位：千元)", "小計(單位：千元)" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財1-1.國立學校可用資金、本年度現金增減情形-以「校」統計";
		}
	}
}
