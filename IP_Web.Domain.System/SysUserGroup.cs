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
    public class SysUserGroup : RepositoryBase<SYS_B_USER_GROUP>, ISysUserGroup
    {
        public SysUserGroup()
            : this(new IPContextFactory())
        {
        }
        public SysUserGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        protected override Expression<Func<SYS_B_USER_GROUP, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_GROUP_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER_GROUP, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP, bool>> SearchFilters(SYS_B_USER_GROUP obj)
        {
            return x => x.USER_GROUP_KEY == obj.USER_GROUP_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_KEY == pk;
        }
    }

    public class SysUserGrouplog : RepositoryBase<SYS_B_USER_GROUP_LOG>, ISysUserGroupLog
    {
        public SysUserGrouplog()
            : this(new IPContextFactory())
        {
        }
        public SysUserGrouplog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_USER_GROUP_LOG, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_GROUP_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER_GROUP_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_GROUP_LOG, bool>> SearchFilters(SYS_B_USER_GROUP_LOG obj)
        {
            return x => x.USER_GROUP_KEY == obj.USER_GROUP_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_GROUP_KEY == pk;
        }
    }
}
