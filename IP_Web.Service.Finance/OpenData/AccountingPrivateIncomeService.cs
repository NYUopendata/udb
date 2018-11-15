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
    public class AccountingPrivateIncomeService : ServiceBase<AccountingPrivateIncomeViewModel, OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW, AccountingPrivateIncome>, IAccountingPrivateIncomeService
    {
        public AccountingPrivateIncomeService()
            : this(new AccountingPrivateIncome())
        {

        }
        public AccountingPrivateIncomeService(AccountingPrivateIncome obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPrivateIncomeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingPrivateIncomeViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingPrivateIncomeViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingPrivateIncomeViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingPrivateIncomeViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                               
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
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,
        //                         D_10_COUNT = opendataStudent.D_10_COUNT.Value,
        //                         D_11_COUNT = opendataStudent.D_11_COUNT.Value,
        //                         D_12_COUNT = opendataStudent.D_12_COUNT.Value,
        //                         D_13_COUNT = opendataStudent.D_13_COUNT.Value,
        //                         D_14_COUNT = opendataStudent.D_14_COUNT.Value,
        //                         D_15_COUNT = opendataStudent.D_15_COUNT.Value,
        //                         D_16_COUNT = opendataStudent.D_16_COUNT.Value,
        //                         D_17_COUNT = opendataStudent.D_17_COUNT.Value,
        //                         D_18_COUNT = opendataStudent.D_18_COUNT.Value,
        //                         D_19_COUNT = opendataStudent.D_19_COUNT.Value,
        //                         D_20_COUNT = opendataStudent.D_20_COUNT.Value,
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

        //public override List<AccountingPrivateIncomeViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingPrivateIncomeViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingPrivateIncomeViewModel GetSingle(string pk)
        {
            AccountingPrivateIncomeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  {" "
													, "統計說明"
													, "一、學年度：係指【學年度】為篩選條件。"
													, "二、學校類別：係指【一般大學、技專校院】等。"
													, "三、學校：係指【學校校名】。"
													, "四、各項收入情形"
													,"1. 係指學校之學雜費收入、推廣及產學收入、補助收入、受贈收入、利息收入、投資、基金及附屬機構收益及其他收入等分類及合計。"
													,"2. 其他收入係指主要為試務費收入、住宿費收入及財產交易賸餘等收入。"
													, "五、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
													, "六、備註：本表之各項金額數據以新臺幣「千元」為統計單位。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "學年度","學校類別", "學校統計處代碼", "學校"
						, "學雜費收入金額(單位：千元)", "學雜費收入%"
						,"推廣及產學收入金額(單位：千元)","推廣及產學收入%"
						,"補助收入金額(單位：千元)","補助收入%"
						,"受贈收入金額(單位：千元)","受贈收入%"
						,"利息收入金額(單位：千元)","利息收入%"
						,"投資、基金及附屬機構收益金額(單位：千元)","投資、基金及附屬機構收益%"
						,"其他收入金額(單位：千元)","其他收入%"
						,"合計金額(單位：千元)","合計%"

				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", /*"BUILD_TYPE_NAME",*/ "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
						, "D_20_COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財2-6.私立學校各項收入情形-以「校」統計";
		}
	}
}
