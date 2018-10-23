using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.System
{
    public class AccountingWeb : RepositoryBase<ACCOUNTING_WEB_ADDRESS>, IAccountingWeb
	{
        public AccountingWeb()
            : this(new HeipContextFactory())
        {
        }
        public AccountingWeb(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<ACCOUNTING_WEB_ADDRESS, object>> pkFieldExpression
        {
            get { return x => x.WEB_ADDRESS_KEY; }
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS, bool>> SearchFilters(ACCOUNTING_WEB_ADDRESS obj)
        {
            return x => x.WEB_ADDRESS_KEY == obj.WEB_ADDRESS_KEY;
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.WEB_ADDRESS_KEY == pk;
        }
    }

    public class AccountingWebLog : RepositoryBase<ACCOUNTING_WEB_ADDRESS_LOG>, IAccountingWebLog
	{
        public AccountingWebLog()
            : this(new HeipContextFactory())
        {
        }
        public AccountingWebLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<ACCOUNTING_WEB_ADDRESS_LOG, object>> pkFieldExpression
        {
            get { return x => x.WEB_ADDRESS_KEY; }
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS_LOG, bool>> SearchFilters(ACCOUNTING_WEB_ADDRESS_LOG obj)
        {
            return x => x.WEB_ADDRESS_KEY == obj.WEB_ADDRESS_KEY;
        }

        public override Expression<Func<ACCOUNTING_WEB_ADDRESS_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.WEB_ADDRESS_KEY == pk;
        }
    }
}
