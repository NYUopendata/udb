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
    public class SystemLogOperation : RepositoryBase<S_Operation_Log>, ISystemLogOperation
	{
        public SystemLogOperation()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemLogOperation(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_Operation_Log, object>> pkFieldExpression
        {
            get { return ent => ent.OL_SID; }
        }

        public override Expression<Func<S_Operation_Log, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_Operation_Log, bool>> SearchFilters(S_Operation_Log obj)
        {
            return x => x.OL_SID == obj.OL_SID;
        }

        public override Expression<Func<S_Operation_Log, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.OL_SID.ToString() == pk;
        }
    }
}
