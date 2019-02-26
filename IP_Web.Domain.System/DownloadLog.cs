using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System
{
    public class DownloadLog : RepositoryBase<SYS_DOWNLOAD_LOG>, IDownloadLog
	{
        public DownloadLog()
          : this(new HeipContextFactory())
        {
        }

        public DownloadLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_DOWNLOAD_LOG, object>> pkFieldExpression => ent => ent.DOWNLOAD_LOG_KEY;

        public override Expression<Func<SYS_DOWNLOAD_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_DOWNLOAD_LOG, bool>> SearchFilters(SYS_DOWNLOAD_LOG obj)
        {
            return x => x.DOWNLOAD_LOG_KEY == obj.DOWNLOAD_LOG_KEY;
        }

        public override Expression<Func<SYS_DOWNLOAD_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DOWNLOAD_LOG_KEY == pk;
        }
    }
}