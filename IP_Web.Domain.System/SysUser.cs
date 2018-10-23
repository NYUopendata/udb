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
    public class SysUser : RepositoryBase<SYS_B_USER>, ISysUser
    {
        public SysUser()
            : this(new IPContextFactory())
        {
        }
        public SysUser(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        protected override Expression<Func<SYS_B_USER, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER, bool>> SearchFilters(SYS_B_USER obj)
        {
            return x => x.USER_KEY == obj.USER_KEY;
        }

        public override Expression<Func<SYS_B_USER, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_KEY == pk;
        }
    }

    public class SysUserLog : RepositoryBase<SYS_B_USER_LOG>, ISysUserLog
    {
        public SysUserLog()
            : this(new IPContextFactory())
        {
        }
        public SysUserLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_USER_LOG, object>> pkFieldExpression
        {
            get
            {
                return x => x.USER_KEY;
            }
        }

        public override Expression<Func<SYS_B_USER_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_USER_LOG, bool>> SearchFilters(SYS_B_USER_LOG obj)
        {
            return x => x.USER_KEY == obj.USER_KEY;
        }

        public override Expression<Func<SYS_B_USER_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.USER_KEY == pk;
        }
    }
}
