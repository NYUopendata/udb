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
    public class SystemAuthorityIdentity : RepositoryBase<B_User_Kind>, ISystemAuthorityIdentity
	{
        public SystemAuthorityIdentity()
            : this(new MediaContextFactory())
        {
        }

        public SystemAuthorityIdentity(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_User_Kind, object>> pkFieldExpression
        {
            get { return ent => ent.UK_idno; }
        }

        public override Expression<Func<B_User_Kind, bool>> GetFilters()
        {
			//return x => x.ACTIVE.Equals("Y");
			throw new NotImplementedException();
		}

        public override Expression<Func<B_User_Kind, bool>> SearchFilters(B_User_Kind obj)
        {
            return x => x.UK_idno == obj.UK_idno;
        }

        public override Expression<Func<B_User_Kind, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UK_idno == pk;
        }
    }
}
