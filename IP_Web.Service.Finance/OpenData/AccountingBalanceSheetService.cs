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
    public class AccountingBalanceSheetService : ServiceBase<AccountingBalanceSheetViewModel, OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW, AccountingBalanceSheet>, IAccountingBalanceSheetService
    {
        public AccountingBalanceSheetService()
            : this(new AccountingBalanceSheet())
        {

        }
        public AccountingBalanceSheetService(AccountingBalanceSheet obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingBalanceSheetViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingBalanceSheetViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingBalanceSheetViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingBalanceSheetReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingBalanceSheetViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         YEAR_TYPE = opendataStudent.YEAR_TYPE,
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

        //public override List<AccountingBalanceSheetViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingBalanceSheetViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingBalanceSheetViewModel GetSingle(string pk)
        {
            AccountingBalanceSheetViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、年度別：係指【年度】為篩選條件。"
													  , "二、設立別：係指【國立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、負債金額：係指【負債金額】，亦即負債總額扣除應付代管資產。"
													  , "六、總資產金額：係指【總資產金額】，亦即資產總額扣除代管資產淨額。"
													  , "七、負債占總資產比率   ："
													  , "1.  負債占總資產比率(%)＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）"
													  , "2.  說明："
													  , "(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
													  , "(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
													  , "八、備註："
													  , "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
													  , "2.  本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"
													  , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "負債金額(單位：千元)", "總資產金額(單位：千元)", "負債占總資產比率" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財1-3.國立學校負債占總資產比率-以「校」統計";
		}
	}
}
