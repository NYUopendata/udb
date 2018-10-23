using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;

namespace IP_Web.Domain.System
{
    public class SysUserGroupMatch : RepositoryBase<SYS_B_USER_GROUP_MATCH>, ISysUserGroupMatch
    {
        public SysUserGroupMatch()
            : this(new IPContextFactory())
        {
        }
        public SysUserGroupMatch(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_USER_GROUP_MATCH, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_GROUP_MATCH_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH, bool>> SearchFilters(SYS_B_USER_GROUP_MATCH obj)
        {
            return x => x.USER_GROUP_MATCH_KEY == obj.USER_GROUP_MATCH_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_MATCH_KEY == pk;
        }
    }

    public class SysUserGroupMatchLog : RepositoryBase<SYS_B_USER_GROUP_MATCH_LOG>, ISysUserGroupMatchLog
    {
        public SysUserGroupMatchLog()
            : this(new IPContextFactory())
        {
        }
        public SysUserGroupMatchLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        protected override Expression<Func<SYS_B_USER_GROUP_MATCH_LOG, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_GROUP_MATCH_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH_LOG, bool>> SearchFilters(SYS_B_USER_GROUP_MATCH_LOG obj)
        {
            return x => x.USER_GROUP_MATCH_KEY == obj.USER_GROUP_MATCH_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_MATCH_KEY == pk;
        }
    }
}
