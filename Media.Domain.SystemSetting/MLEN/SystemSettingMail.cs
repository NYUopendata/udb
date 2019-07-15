using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using Media.Domain.SystemSetting.MLEN.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.MLEN
{
    public class SystemSettingMail : RepositoryBase<S_System_Server>, ISystemSettingMail
	{
        public SystemSettingMail()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemSettingMail(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_System_Server, object>> pkFieldExpression
        {
            get { return ent => ent.SY_idno; }
        }

        public override Expression<Func<S_System_Server, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_System_Server, bool>> SearchFilters(S_System_Server obj)
        {
            return x => x.SY_idno == obj.SY_idno;
        }

        public override Expression<Func<S_System_Server, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.SY_idno.ToString() == pk;
        }
    }
}
