using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using Media.Domain.SystemAuthority.MLEN.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.OpenData
{
    public class SystemAuthorityManagement : RepositoryBase<B_User_Data>, ISystemAuthorityManagement
	{
        public SystemAuthorityManagement()
            : this(new MediaContextFactory())
        {
        }

        public SystemAuthorityManagement(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_User_Data, object>> pkFieldExpression
        {
            get { return ent => ent.UD_idno; }
        }

        public override Expression<Func<B_User_Data, bool>> GetFilters()
        {
			//return x => x.ACTIVE.Equals("Y");
			throw new NotImplementedException();
		}

        public override Expression<Func<B_User_Data, bool>> SearchFilters(B_User_Data obj)
        {
            return x => x.UD_idno == obj.UD_idno;
        }

        public override Expression<Func<B_User_Data, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UD_idno == pk;
        }
    }
}
