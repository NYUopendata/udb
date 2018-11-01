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

        private List<AccountingPrivateBalanceOfPaymentsViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, bool>> whereCondition)
        {
            List<AccountingPrivateBalanceOfPaymentsViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingBalanceSheetReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new AccountingPrivateBalanceOfPaymentsViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 //YEAR_TYPE = opendataStudent.YEAR_TYPE,
                                 UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT.Value,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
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

        public override List<AccountingPrivateBalanceOfPaymentsViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<AccountingPrivateBalanceOfPaymentsViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override AccountingPrivateBalanceOfPaymentsViewModel GetSingle(string pk)
        {
			AccountingPrivateBalanceOfPaymentsViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
