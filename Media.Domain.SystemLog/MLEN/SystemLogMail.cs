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
    public class SystemLogMail : RepositoryBase<S_Log_Mail>, ISystemLogMail
	{
        public SystemLogMail()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemLogMail(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_Log_Mail, object>> pkFieldExpression
        {
            get { return ent => ent.LM_idno; }
        }

        public override Expression<Func<S_Log_Mail, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_Log_Mail, bool>> SearchFilters(S_Log_Mail obj)
        {
            return x => x.LM_idno == obj.LM_idno;
        }

        public override Expression<Func<S_Log_Mail, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.LM_idno.ToString() == pk;
        }
    }
}
