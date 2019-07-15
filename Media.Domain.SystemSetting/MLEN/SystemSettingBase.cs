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
    public class SystemSettingBase : RepositoryBase<S_System_Default>, ISystemSettingBase
	{
        public SystemSettingBase()
            : this(new MediaRecordContextFactory())
        {
        }

        public SystemSettingBase(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<S_System_Default, object>> pkFieldExpression
        {
            get { return ent => ent.SY_idno; }
        }

        public override Expression<Func<S_System_Default, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<S_System_Default, bool>> SearchFilters(S_System_Default obj)
        {
            return x => x.SY_idno == obj.SY_idno;
        }

        public override Expression<Func<S_System_Default, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.SY_idno.ToString() == pk;
        }
    }
}
