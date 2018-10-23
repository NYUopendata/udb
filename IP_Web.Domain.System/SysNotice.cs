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
    public class SysNotice : RepositoryBase<SYS_B_NOTICE>, ISysNotice
    {
        public SysNotice()
            : this(new IPContextFactory())
        {
        }
        public SysNotice(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_NOTICE, object>> pkFieldExpression
        {
            get { return x => x.NOTICE_KEY; }
        }

        public override Expression<Func<SYS_B_NOTICE, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_NOTICE, bool>> SearchFilters(SYS_B_NOTICE obj)
        {
            return x => x.NOTICE_KEY == obj.NOTICE_KEY;
        }

        public override Expression<Func<SYS_B_NOTICE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.NOTICE_KEY == pk;
        }
    }

    public class SysNoticeLog : RepositoryBase<SYS_B_NOTICE_LOG>, ISysNoticeLog
    {
        public SysNoticeLog()
            : this(new IPContextFactory())
        {
        }
        public SysNoticeLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_NOTICE_LOG, object>> pkFieldExpression
        {
            get { return x => x.NOTICE_KEY; }
        }

        public override Expression<Func<SYS_B_NOTICE_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_NOTICE_LOG, bool>> SearchFilters(SYS_B_NOTICE_LOG obj)
        {
            return x => x.NOTICE_KEY == obj.NOTICE_KEY;
        }

        public override Expression<Func<SYS_B_NOTICE_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.NOTICE_KEY == pk;
        }
    }
}
