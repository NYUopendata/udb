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
    public class AccountingFinanceUrlService : ServiceBase<AccountingFinanceUrlViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, AccountingFinanceUrl>, IAccountingFinanceUrlService
    {
        public AccountingFinanceUrlService()
            : this(new AccountingFinanceUrl())
        {

        }
        public AccountingFinanceUrlService(AccountingFinanceUrl obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingFinanceUrlViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<AccountingFinanceUrlViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<AccountingFinanceUrlViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingFinanceUrlReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new AccountingFinanceUrlViewModel()
        //                     { 
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         URL = opendataStudent.URL,                                
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .OrderBy(x=>x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<AccountingFinanceUrlViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<AccountingFinanceUrlViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override AccountingFinanceUrlViewModel GetSingle(string pk)
        {
            AccountingFinanceUrlViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			var webTable = ContextManager.GetObjectSet(new ACCOUNTING_WEB_ADDRESS(), ContextManager.DataAccessHeip).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
			string sUpdateTime = (from A in webTable
									  // where A.CLASS_ID == sClass_ID
								  orderby A.TRX_DATE descending
								  select A.TRX_DATE).First().ToString();

			string[] arStats_Items =   {" "
													, "統計說明"
													, "一、設立別：係指【國立】大學校院等分類。。"
													, "二、學校類別：係指【一般大學、技專校院】等。"
													, "三、學校名稱：係指【學校校名】。"
													,"四、財務報表公告網址：係指學校財務報表公告網址。"
													, "五、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
													, "六、備註："
													,"1. 本表不包括臺北市立大學資訊。"
													,"2. 資料更新時間 : "+sUpdateTime
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "設立別", "學校類別", "學校統計處代碼", "學校名稱", "財務報告公告網址" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "URL" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "財1-4.國立學校財務報表公告網址";
		}
	}
}
