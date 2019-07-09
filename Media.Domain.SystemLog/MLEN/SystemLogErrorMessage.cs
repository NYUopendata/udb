using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Teacher.OpenData.Interface;
using MediaLiteracyBackend.MLEN.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.OpenData
{
    public class SystemLogErrorMessage : RepositoryBase<S_Log_Error>, ISystemLogErrorMessage
	{
        public SystemLogErrorMessage()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemLogErrorMessage(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_Log_Error, object>> pkFieldExpression
        {
            get { return ent => ent.LE_idno; }
        }

        public override Expression<Func<S_Log_Error, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_Log_Error, bool>> SearchFilters(S_Log_Error obj)
        {
            return x => x.LE_idno == obj.LE_idno;
        }

        public override Expression<Func<S_Log_Error, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.LE_idno.ToString() == pk;
        }
    }
}
