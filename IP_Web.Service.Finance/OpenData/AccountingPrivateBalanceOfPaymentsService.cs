using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingPrivateBalanceOfPaymentsService : ServiceBase<AccountingPrivateBalanceOfPaymentsViewModel, OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, AccountingPrivateBalanceOfPayments>, IAccountingPrivateBalanceOfPaymentsService
	{
        public AccountingPrivateBalanceOfPaymentsService()
            : this(new AccountingPrivateBalanceOfPayments())
        {

        }
        public AccountingPrivateBalanceOfPaymentsService(AccountingPrivateBalanceOfPayments obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPrivateBalanceOfPaymentsViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingPrivateBalanceOfPaymentsViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingPrivateBalanceOfPaymentsViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingBalanceSheetReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingPrivateBalanceOfPaymentsViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         //YEAR_TYPE = opendataStudent.YEAR_TYPE,
        //                         UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<AccountingPrivateBalanceOfPaymentsViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingPrivateBalanceOfPaymentsViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingPrivateBalanceOfPaymentsViewModel GetSingle(string pk)
        {
			AccountingPrivateBalanceOfPaymentsViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、年度別：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、各項收入：凡該學年度交易或其他事項所產生之資產增加或負債減少等各種收益或利得。包括學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及受贈收入、附屬機構收益、財務收入、銷貨收入、其他收入。"
													  , "六、各項支出：凡該學年度交易或其他事項所產生之資產減少或負債增加等各種費用或短絀。包括董事會支出、行政管理支出、教學研究及訓輔支出、獎助學金支出、推廣教育支出、產學合作支出、其他教學活動支出、附屬機構損失、財務費用、銷貨成本、其他支出。"
													  , "七、本期餘絀：凡學校該學年度賸餘或短絀者屬之。"
													  //, "1.  負債占總資產比率(%)＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）"
													  //, "2.  說明："
													  //, "(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
													  //, "(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
													  , "八、備註：本表之各項金額數據以新臺幣「千元」為統計單位。"
													  //, "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
													  , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "收支餘絀情形(單位：千元)各項收入", "收支餘絀情形(單位：千元)各項支出", "收支餘絀情形(單位：千元)本期餘絀"
					 };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財2-10.私立學校收支餘絀情形表-以「校」統計";
		}
	}
}
