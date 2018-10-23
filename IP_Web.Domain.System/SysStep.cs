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
    public class SysStep : RepositoryBase<SBRM_STEP>, ISysStep
    {
        public SysStep()
            : this(new IPContextFactory())
        {
        }
        public SysStep(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRM_STEP, object>> pkFieldExpression
        {
            get { return x => x.STEP_KEY; }
        }

        public override Expression<Func<SBRM_STEP, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRM_STEP, bool>> SearchFilters(SBRM_STEP obj)
        {
            return x => x.STEP_KEY == obj.STEP_KEY;
        }

        public override Expression<Func<SBRM_STEP, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STEP_KEY == pk;
        }
    }

    public class SysStepLog : RepositoryBase<SBRM_STEP_LOG>, ISysStepLog
    {
        public SysStepLog()
            : this(new IPContextFactory())
        {
        }
        public SysStepLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRM_STEP_LOG, object>> pkFieldExpression
        {
            get { return x => x.STEP_KEY; }
        }

        public override Expression<Func<SBRM_STEP_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRM_STEP_LOG, bool>> SearchFilters(SBRM_STEP_LOG obj)
        {
            return x => x.STEP_KEY == obj.STEP_KEY;
        }

        public override Expression<Func<SBRM_STEP_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STEP_KEY == pk;
        }
    }
}
