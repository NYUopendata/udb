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
    public class AccountingPrivateTuitionsFeesIncomeService : ServiceBase<AccountingTuitionsFeesIncomeViewModel, OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW, AccountingTuitionsFeesIncome>, IAccountingTuitionsFeesIncomeService
    {
        public AccountingPrivateTuitionsFeesIncomeService()
            : this(new AccountingTuitionsFeesIncome())
        {

        }
        public AccountingPrivateTuitionsFeesIncomeService(AccountingTuitionsFeesIncome obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingTuitionsFeesIncomeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingTuitionsFeesIncomeViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingTuitionsFeesIncomeViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingTuitionsFeesIncomeReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingTuitionsFeesIncomeViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         YEAR_TYPE = opendataStudent.YEAR_TYPE,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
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

        //public override List<AccountingTuitionsFeesIncomeViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingTuitionsFeesIncomeViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingTuitionsFeesIncomeViewModel GetSingle(string pk)
        {
            AccountingTuitionsFeesIncomeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =   {" "
													  , "統計說明"
													  , "一、年度別：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、學雜費收入：	係指學校【學雜費收入】，為私立學校決算「收支餘絀表」之「學雜費收入」。"
													  , "六、總收入 ：係指學校【總收入】，為私立學校決算「收支餘絀表」之「各項收入(經常門)」+「現金收支概況表」之「出售資產現金收入(資本門)」。"
													  , "七、學雜費收入占總收入之比率：係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"
													  , "八、備註：本表之各項金額數據以新臺幣「千元」為統計單位。"
													  , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "學雜費收入(單位：千元)", "業務總收入(總收入)(單位：千元)", "學雜費收入占總收入之比率" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財2-2.私立學校學雜費收入占總收入比率-以「校」統計";
		}
	}
}
