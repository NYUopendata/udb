using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using Media.Domain.SystemLog.MLEN.Interface;
using MediaLiteracyBackend.DataAccess.MLEN.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.MLEN
{
    public class SystemLogDownload : RepositoryBase<S_Log_Download>, ISystemLogDownload
	{
        public SystemLogDownload()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemLogDownload(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_Log_Download, object>> pkFieldExpression
        {
            get { return ent => ent.LD_idno; }
        }

        public override Expression<Func<S_Log_Download, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_Log_Download, bool>> SearchFilters(S_Log_Download obj)
        {
            return x => x.LD_idno == obj.LD_idno;
        }

        public override Expression<Func<S_Log_Download, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.LD_idno.ToString() == pk;
        }
    }
}
