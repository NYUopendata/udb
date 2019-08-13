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
    public class SystemLogLogin : RepositoryBase<S_Log_Login>, ISystemLogLogin
	{
        public SystemLogLogin()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemLogLogin(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_Log_Login, object>> pkFieldExpression
        {
            get { return ent => ent.LL_idno; }
        }

        public override Expression<Func<S_Log_Login, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_Log_Login, bool>> SearchFilters(S_Log_Login obj)
        {
            return x => x.LL_idno == obj.LL_idno;
        }

        public override Expression<Func<S_Log_Login, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.LL_idno.ToString() == pk;
        }
    }
}
