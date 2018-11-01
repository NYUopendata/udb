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
    public class AccountingPrivateCurrentExpenditureService : ServiceBase<AccountingPrivateCurrentExpenditureViewModel, OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW, AccountingPrivateCurrentExpenditure>, IAccountingPrivateCurrentExpenditureService
    {
        public AccountingPrivateCurrentExpenditureService()
            : this(new AccountingPrivateCurrentExpenditure())
        {

        }
        public AccountingPrivateCurrentExpenditureService(AccountingPrivateCurrentExpenditure obj)
            : base(obj)
        { }

        public override IResult Validation(AccountingPrivateCurrentExpenditureViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<AccountingPrivateCurrentExpenditureViewModel> ReadData(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW, bool>> whereCondition)
        {
            List<AccountingPrivateCurrentExpenditureViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("AccountingPrivateOftenSpendViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new AccountingPrivateCurrentExpenditureViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                               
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
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 D_9_COUNT = opendataStudent.D_9_COUNT.Value,
                                 D_10_COUNT = opendataStudent.D_10_COUNT.Value,
                                 D_11_COUNT = opendataStudent.D_11_COUNT.Value,
                                 D_12_COUNT = opendataStudent.D_12_COUNT.Value,
                                 D_13_COUNT = opendataStudent.D_13_COUNT.Value,
                                 D_14_COUNT = opendataStudent.D_14_COUNT.Value,
								 D_15_COUNT = opendataStudent.D_15_COUNT.Value,
								 //D_15_COUNT = (opendataStudent.D_15_COUNT.Value<=0)?0: opendataStudent.D_15_COUNT.Value,
								 D_16_COUNT = opendataStudent.D_16_COUNT.Value,
                                 D_17_COUNT = opendataStudent.D_17_COUNT.Value,
                                 D_18_COUNT = opendataStudent.D_18_COUNT.Value,
								 D_19_COUNT = opendataStudent.D_19_COUNT.Value,
								 //D_19_COUNT = (opendataStudent.D_19_COUNT.Value <= 0) ? 0 : opendataStudent.D_15_COUNT.Value,
								 D_20_COUNT = opendataStudent.D_20_COUNT.Value,
                                 D_21_COUNT = opendataStudent.D_21_COUNT.Value,
                                 D_22_COUNT = opendataStudent.D_22_COUNT.Value,
                                 D_23_COUNT = opendataStudent.D_23_COUNT.Value,
                                 D_24_COUNT = opendataStudent.D_24_COUNT.Value,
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

        public override List<AccountingPrivateCurrentExpenditureViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<AccountingPrivateCurrentExpenditureViewModel> GetAll(Expression<Func<OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override AccountingPrivateCurrentExpenditureViewModel GetSingle(string pk)
        {
            AccountingPrivateCurrentExpenditureViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
