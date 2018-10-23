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
    public class SysUserGroupFunction : RepositoryBase<SYS_B_USER_GROUP_FUNCTION>, ISysUserGroupFuction
    {
        public SysUserGroupFunction()
            : this(new IPContextFactory())
        {
        }
        public SysUserGroupFunction(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_USER_GROUP_FUNCTION, object>> pkFieldExpression
        {
            get{return x => x.USER_GROUP_FUN_KEY;}
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION, bool>> SearchFilters(SYS_B_USER_GROUP_FUNCTION obj)
        {
            return x => x.USER_GROUP_FUN_KEY == obj.USER_GROUP_FUN_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_FUN_KEY == pk;
        }
    }

    public class SysUserGroupFunctionLog : RepositoryBase<SYS_B_USER_GROUP_FUNCTION_LOG>, ISysUserGroupFuctionLog
    {
        public SysUserGroupFunctionLog()
            : this(new IPContextFactory())
        {
        }
        public SysUserGroupFunctionLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_USER_GROUP_FUNCTION_LOG, object>> pkFieldExpression
        {
            get { return x => x.USER_GROUP_FUN_KEY; }
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION_LOG, bool>> SearchFilters(SYS_B_USER_GROUP_FUNCTION_LOG obj)
        {
            return x => x.USER_GROUP_FUN_KEY == obj.USER_GROUP_FUN_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_FUNCTION_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_FUN_KEY == pk;
        }
    }
}
