using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using IP_Web.Damain.Helper.Result.Interface;
using IP_Web.Damain.Helper.Result;
using IP_Web.Damain.Service.Report;

namespace IP_Web.Service.System
{
    public class AccountingWebService : ServiceBase<AccountingWebViewModel, ACCOUNTING_WEB_ADDRESS, AccountingWeb, ACCOUNTING_WEB_ADDRESS_LOG>, IAccountingWebService
    {
        public AccountingWebService()
            : this(new AccountingWeb(), new AccountingWebLog())
        {
        }

        public AccountingWebService(AccountingWeb obj, AccountingWebLog log)
            : base(obj, log)
        { }

        public override IEnumerable<AccountingWebViewModel> GetAll()
        {
            //List<AccountingWebViewModel> resultTable;
            //using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessHeip))
            //{
            //	var query = (from tblAccountingWebList in db.ACCOUNTING_WEB_ADDRESS
            //				 join university in db.SYS_B_UNIVERSITY on tblAccountingWebList.UNIVERSITY_KEY equals university.UNIVERSITY_KEY
            //				 join universityMtl in db.SBRD_UNIVERSITY_MTL on university.UNIVERSITY_ID equals universityMtl.STAT_UNIVERSITY_ID
            //				 where tblAccountingWebList.ACTIVE.Equals("Y") && universityMtl.ACTIVE.Equals("Y")
            //				 orderby universityMtl.STAT_UNIVERSITY_ID descending
            //				 select new AccountingWebViewModel()
            //				 {
            //					 RPT_SEQ = tblAccountingWebList.RPT_SEQ,
            //					 WEB_ADDRESS_KEY = tblAccountingWebList.WEB_ADDRESS_KEY,
            //					 WEB_ADDRESS_SERIAL_KEY = tblAccountingWebList.WEB_ADDRESS_SERIAL_KEY,
            //					 UNIVERSITY_KEY = tblAccountingWebList.UNIVERSITY_KEY,
            //					 UNIVERSITY_ID = universityMtl.STAT_UNIVERSITY_ID,
            //					 UNIVERSITY_NAME = universityMtl.UNIVERSITY_CHT_NAME,
            //					 BUILD_TYPE_ID = universityMtl.BUILD_TYPE,
            //					 UNIVERSITY_TYPE_ID = universityMtl.UNIVERSITY_TYPE,
            //					 YEAR = tblAccountingWebList.YEAR,
            //					 DATA_SOURCE = tblAccountingWebList.DATA_SOURCE,
            //					 WEB_ADDRESS = tblAccountingWebList.WEB_ADDRESS,
            //					 HAVE_DATA = tblAccountingWebList.HAVE_DATA,
            //					 TRX_DATE = tblAccountingWebList.TRX_DATE,
            //				 }).AsNoTracking();
            //	resultTable = query.ToList();
            //}

            var webTable = ContextManager.GetObjectSet(new ACCOUNTING_WEB_ADDRESS(), ContextManager.DataAccessHeip).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var universityTable = ContextManager.GetObjectSet(new DataAccess.Heip.SYS_B_UNIVERSITY(), ContextManager.DataAccessHeip).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var universityIPTable = ContextManager.GetObjectSet(new DataAccess.IP.SBRD_UNIVERSITY_MTL(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            //var user = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var resultTable = from webList in Entity.GetAll(x => x.ACTIVE.Equals("Y"))
                              join UT in universityTable on webList.UNIVERSITY_KEY equals UT.UNIVERSITY_KEY
                              join UIT in universityIPTable on UT.UNIVERSITY_ID equals UIT.STAT_UNIVERSITY_ID
                              //join U in user on webList.TRX_USER_KEY equals U.USER_KEY
                              where UT.ACTIVE.Equals("Y") && UIT.ACTIVE.Equals("Y")
                              select new AccountingWebViewModel()
                              {
                                  RPT_SEQ = webList.RPT_SEQ,
                                  WEB_ADDRESS_KEY = webList.WEB_ADDRESS_KEY,
                                  WEB_ADDRESS_SERIAL_KEY = webList.WEB_ADDRESS_SERIAL_KEY,
                                  UNIVERSITY_NAME = UIT.UNIVERSITY_CHT_NAME,
                                  BUILD_TYPE_ID = UIT.BUILD_TYPE,
                                  UNIVERSITY_ID = UT.UNIVERSITY_ID,
                                  UNIVERSITY_TYPE_ID = UIT.UNIVERSITY_TYPE,
                                  YEAR = webList.YEAR,
                                  DATA_SOURCE = webList.DATA_SOURCE,
                                  UNIVERSITY_KEY = webList.UNIVERSITY_KEY,
                                  WEB_ADDRESS = webList.WEB_ADDRESS,
                                  HAVE_DATA = webList.HAVE_DATA,
                                  TRX_DATE = webList.TRX_DATE,
                                  TRX_USER_KEY = webList.TRX_USER_KEY,
                                  TRX_USER_SERIAL_KEY = webList.TRX_USER_SERIAL_KEY
                              };

            return resultTable.ToList();
        }

        public override IResult Validation(AccountingWebViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}