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

        private List<AccountingCashFlowsStatementViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, bool>> whereCondition)
        {
            List<AccountingCashFlowsStatementViewModel> resultTable = new List<ViewModel.AccountingCashFlowsStatementViewModel>();
            
                using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingCashFlowsStatementReportViewModel"))
                {
                    var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW.Where(whereCondition)
                                 select new AccountingCashFlowsStatementViewModel()
                                 {
                                     YEAR = opendataStudent.YEAR,
                                     YEAR_TYPE = opendataStudent.YEAR_TYPE,
                                     UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                     UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                     BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                     UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                     BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                     UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                     UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                     D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                     D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                     D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                     D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                     D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                     ACTIVE = opendataStudent.ACTIVE
                                 })
                                 .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .AsNoTracking();
                    resultTable = query.ToList();
                    db.Dispose();
            }
            return resultTable.ToList();
        }

        public override List<AccountingCashFlowsStatementViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<AccountingCashFlowsStatementViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override AccountingCashFlowsStatementViewModel GetSingle(string pk)
        {
            AccountingCashFlowsStatementViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}
