using IP_Web.DataAccess.IP;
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

namespace IP_Web.Domain.System
{
    public class SysPeriod : RepositoryBase<SYS_B_PERIOD>, ISysPeriod
    {
        public SysPeriod()
            : this(new IPContextFactory())
        {
        }
        public SysPeriod(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_PERIOD, object>> pkFieldExpression
        {
            get{return x => x.PERIOD_KEY;}
        }

        public override Expression<Func<SYS_B_PERIOD, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_PERIOD, bool>> SearchFilters(SYS_B_PERIOD obj)
        {
            return x => x.PERIOD_KEY == obj.PERIOD_KEY;
        }

        public override Expression<Func<SYS_B_PERIOD, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PERIOD_KEY == pk;
        }
    }

    public class SysPeriodLog : RepositoryBase<SYS_B_PERIOD_LOG>, ISysPeriodLog
    {
        public SysPeriodLog()
            : this(new IPContextFactory())
        {
        }
        public SysPeriodLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_PERIOD_LOG, object>> pkFieldExpression
        {
            get { return x => x.PERIOD_KEY; }
        }

        public override Expression<Func<SYS_B_PERIOD_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_PERIOD_LOG, bool>> SearchFilters(SYS_B_PERIOD_LOG obj)
        {
            return x => x.PERIOD_KEY == obj.PERIOD_KEY;
        }

        public override Expression<Func<SYS_B_PERIOD_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PERIOD_KEY == pk;
        }
    }
}
