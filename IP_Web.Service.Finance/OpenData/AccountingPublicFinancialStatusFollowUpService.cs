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
    public class AccountingPublicFinancialStatusFollowUpService : ServiceBase<AccountingPublicFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, AccountingPublicFinancialStatusFollowUp>, IAccountingPublicFinancialStatusFollowUpService
    {
        public AccountingPublicFinancialStatusFollowUpService()
            : this(new AccountingPublicFinancialStatusFollowUp())
        {

        }
        public AccountingPublicFinancialStatusFollowUpService(AccountingPublicFinancialStatusFollowUp obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPublicFinancialStatusFollowUpViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<AccountingPublicFinancialStatusFollowUpViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        {
            List<AccountingPublicFinancialStatusFollowUpViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingPublicFinancialStatusFollowUpViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new AccountingPublicFinancialStatusFollowUpViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                               
                                 UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 AUDIT_RANGE = opendataStudent.AUDIT_RANGE,
                                 D_5_COUNT = opendataStudent.D_5_COUNT==0?" " : opendataStudent.D_5_COUNT.Value.ToString(),
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                 D_10_COUNT = opendataStudent.D_10_COUNT.Value,
                                 D_11_COUNT = opendataStudent.D_11_COUNT,
                                 D_12_COUNT = opendataStudent.D_12_COUNT,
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

        public override List<AccountingPublicFinancialStatusFollowUpViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<AccountingPublicFinancialStatusFollowUpViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override AccountingPublicFinancialStatusFollowUpViewModel GetSingle(string pk)
        {
            AccountingPublicFinancialStatusFollowUpViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
