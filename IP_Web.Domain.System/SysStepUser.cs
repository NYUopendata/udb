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
    public class SysStepUser : RepositoryBase<SBRM_STEP_USER>, ISysStepUser
    {
        public SysStepUser()
            : this(new IPContextFactory())
        {
        }
        public SysStepUser(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRM_STEP_USER, object>> pkFieldExpression
        {
            get { return x => x.STEP_USER_KEY; }
        }

        public override Expression<Func<SBRM_STEP_USER, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRM_STEP_USER, bool>> SearchFilters(SBRM_STEP_USER obj)
        {
            return x => x.STEP_USER_KEY == obj.STEP_USER_KEY;
        }

        public override Expression<Func<SBRM_STEP_USER, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STEP_USER_KEY == pk;
        }
    }

    public class SysStepUserLog : RepositoryBase<SBRM_STEP_USER_LOG>, ISysStepUserLog
    {
        public SysStepUserLog()
            : this(new IPContextFactory())
        {
        }
        public SysStepUserLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRM_STEP_USER_LOG, object>> pkFieldExpression
        {
            get { return x => x.STEP_USER_KEY; }
        }

        public override Expression<Func<SBRM_STEP_USER_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRM_STEP_USER_LOG, bool>> SearchFilters(SBRM_STEP_USER_LOG obj)
        {
            return x => x.STEP_USER_KEY == obj.STEP_USER_KEY;
        }

        public override Expression<Func<SBRM_STEP_USER_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.STEP_USER_KEY == pk;
        }
    }
}
