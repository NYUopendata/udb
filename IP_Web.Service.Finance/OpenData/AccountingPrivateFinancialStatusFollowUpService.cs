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
    public class AccountingPrivateFinancialStatusFollowUpService : ServiceBase<AccountingPrivateFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, AccountingPrivateFinancialStatusFollowUp>, IAccountingPrivateFinancialStatusFollowUpService
    {
        public AccountingPrivateFinancialStatusFollowUpService()
            : this(new AccountingPrivateFinancialStatusFollowUp())
        {

        }
        public AccountingPrivateFinancialStatusFollowUpService(AccountingPrivateFinancialStatusFollowUp obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPrivateFinancialStatusFollowUpViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<AccountingPrivateFinancialStatusFollowUpViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        {
            List<AccountingPrivateFinancialStatusFollowUpViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingPrivateFinancialStatusFollowUpViewModel"))
            {
				var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW.Where(whereCondition)
								 //where opendataStudent.ACTIVE.Equals("Y") 
							 select new AccountingPrivateFinancialStatusFollowUpViewModel()
							 {
								 YEAR = opendataStudent.YEAR,
								 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
								 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
								 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
								 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
								 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
								 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
								 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
								 AUDIT_RANGE = opendataStudent.AUDIT_RANGE,
								 D_5_COUNT = opendataStudent.D_5_COUNT == 0 ? " " : opendataStudent.D_5_COUNT == 1 ? "V" : opendataStudent.D_5_COUNT.ToString(),
								 D_6_COUNT = opendataStudent.D_6_COUNT,
								 D_7_COUNT = opendataStudent.D_7_COUNT,
								 D_8_COUNT = opendataStudent.D_8_COUNT,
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

        public override List<AccountingPrivateFinancialStatusFollowUpViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<AccountingPrivateFinancialStatusFollowUpViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override AccountingPrivateFinancialStatusFollowUpViewModel GetSingle(string pk)
        {
            AccountingPrivateFinancialStatusFollowUpViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
