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
    public class SysSystemDetail : RepositoryBase<SYS_SYSTEM_DET>, ISysSystemDetail
    {
        public SysSystemDetail()
            : this(new IPContextFactory())
        {
        }
        public SysSystemDetail(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_SYSTEM_DET, object>> pkFieldExpression
        {
            get { return x => x.SYSTEM_DET_KEY; }
        }

        public override Expression<Func<SYS_SYSTEM_DET, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_SYSTEM_DET, bool>> SearchFilters(SYS_SYSTEM_DET obj)
        {
            return x => x.SYSTEM_DET_KEY == obj.SYSTEM_DET_KEY;
        }

        public override Expression<Func<SYS_SYSTEM_DET, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.SYSTEM_DET_KEY == pk;
        }
    }

    public class SysSystemDetailLog : RepositoryBase<SYS_SYSTEM_DET_LOG>, ISysSystemDetailLog
    {
        public SysSystemDetailLog()
            : this(new IPContextFactory())
        {
        }
        public SysSystemDetailLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_SYSTEM_DET_LOG, object>> pkFieldExpression
        {
            get { return x => x.SYSTEM_DET_KEY; }
        }

        public override Expression<Func<SYS_SYSTEM_DET_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_SYSTEM_DET_LOG, bool>> SearchFilters(SYS_SYSTEM_DET_LOG obj)
        {
            return x => x.SYSTEM_DET_KEY == obj.SYSTEM_DET_KEY;
        }

        public override Expression<Func<SYS_SYSTEM_DET_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.SYSTEM_DET_KEY == pk;
        }
    }
}
