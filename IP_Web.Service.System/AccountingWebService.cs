using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.PageParameter;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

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

        public List<AccountingWebViewModel> AddAccountingWebUniversity(AccountingWebViewModel obj)
        {
            UniversityMtlService universityMtlService = new UniversityMtlService();
            var universitylist = universityMtlService.GetAll(x => x.ACTIVE.Equals("Y")).Where(y => y.UNIVERSITY_CHT_NAME.Contains(obj.UNIVERSITY_NAME)).ToList();

            var result = (from uml in universitylist
                          select new AccountingWebViewModel()
                          {
                              RPT_SEQ = uml.RPT_SEQ,
                              WEB_ADDRESS_KEY = IPEntities.GetsysKey("SEQ_RPT"),
                              WEB_ADDRESS_SERIAL_KEY = obj.WEB_ADDRESS_SERIAL_KEY,
                              UNIVERSITY_NAME = uml.UNIVERSITY_CHT_NAME,
                              BUILD_TYPE_ID = uml.BUILD_TYPE,
                              UNIVERSITY_ID = uml.STAT_UNIVERSITY_ID,
                              UNIVERSITY_TYPE_ID = uml.UNIVERSITY_TYPE,
                              //YEAR = uml.YEAR,
                              DATA_SOURCE = "ACCOUNTING",
                              UNIVERSITY_KEY = uml.UNIVERSITY_KEY,
                              //WEB_ADDRESS = uml.WEB_ADDRESS,
                              HAVE_DATA = "Y",
                              //TRX_DATE = uml.TRX_DATE,
                              //TRX_USER_KEY = uml.TRX_USER_KEY,
                              //TRX_USER_SERIAL_KEY = uml.TRX_USER_SERIAL_KEY
                          }).ToList();
            return result;
        }

        //public IResult AddAccountingWebUniversity(AccountingWebViewModel obj)
        //{
        //	AccountingWebViewModel accountingWebViewModel = new AccountingWebViewModel();
        //	AccountingWebService accountingWebService = new AccountingWebService();

        //	accountingWebViewModel.WEB_ADDRESS_KEY = IPEntities.GetsysKey("SEQ_RPT");
        //	accountingWebViewModel.UNIVERSITY_NAME = obj.UNIVERSITY_NAME;
        //	accountingWebViewModel.UNIVERSITY_KEY = universitylist.Where(x => x.UNIVERSITY_CHT_NAME.Equals(obj.UNIVERSITY_NAME)).Select(y => y.UNIVERSITY_KEY).First();
        //	accountingWebViewModel.DATA_SOURCE = "ACCOUNTING";
        //	accountingWebViewModel.HAVE_DATA = "Y";
        //	accountingWebViewModel.TRX_DATE = obj.TRX_DATE;
        //	accountingWebViewModel.TRX_USER_KEY = obj.TRX_USER_KEY;
        //	accountingWebViewModel.TRX_USER_SERIAL_KEY = obj.TRX_USER_SERIAL_KEY;
        //	return accountingWebService.Add(accountingWebViewModel);
        //}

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

        public IEnumerable<AccountingWebViewModel> Filter(AccoutingWebParameterRequest parameters)
        {
            var query = GetAll();
            if (parameters.UNIVERSITY_NAME != null)
                query = query.Where(x => x.UNIVERSITY_NAME.Contains(parameters.UNIVERSITY_NAME));
            if (parameters.UNIVERSITY_ID != null)
                query = query.Where(x => x.UNIVERSITY_ID.Contains(parameters.UNIVERSITY_ID));

            return query;
        }
    }
}