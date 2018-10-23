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
    public class SysFunction : RepositoryBase<SYS_B_FUNCTION>, ISysFunction
    {
        public SysFunction()
            : this(new IPContextFactory())
        {
        }

        public SysFunction(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_FUNCTION, object>> pkFieldExpression
        {
            get { return ent => ent.FUNCTION_KEY; }
        }

        public override Expression<Func<SYS_B_FUNCTION, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_FUNCTION, bool>> SearchFilters(SYS_B_FUNCTION obj)
        {
            return x => x.FUNCTION_KEY == obj.FUNCTION_KEY;
        }

        public override Expression<Func<SYS_B_FUNCTION, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.FUNCTION_KEY == pk;
        }
    }

    public class SysFunctionLog : RepositoryBase<SYS_B_FUNCTION_LOG>, ISysFunctionLog
    {
        public SysFunctionLog()
            : this(new IPContextFactory())
        {
        }

        public SysFunctionLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_FUNCTION_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.FUNCTION_KEY; }
        }

        public override Expression<Func<SYS_B_FUNCTION_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_FUNCTION_LOG, bool>> SearchFilters(SYS_B_FUNCTION_LOG obj)
        {
            return x => x.FUNCTION_KEY == obj.FUNCTION_KEY;
        }

        public override Expression<Func<SYS_B_FUNCTION_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.FUNCTION_KEY == pk;
        }
    }
}
