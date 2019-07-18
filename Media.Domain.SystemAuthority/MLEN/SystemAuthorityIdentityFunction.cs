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
    public class SystemAuthorityIdentityFunction : RepositoryBase<B_Function_Kind2>, ISystemAuthorityIdentityFunction
	{
        public SystemAuthorityIdentityFunction()
            : this(new MediaContextFactory())
        {
        }

        public SystemAuthorityIdentityFunction(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Function_Kind2, object>> pkFieldExpression
        {
            get { return ent => ent.UK_idno; }
        }

        public override Expression<Func<B_Function_Kind2, bool>> GetFilters()
        {
			//return x => x.ACTIVE.Equals("Y");
			throw new NotImplementedException();
		}

        public override Expression<Func<B_Function_Kind2, bool>> SearchFilters(B_Function_Kind2 obj)
        {
            return x => x.UK_idno == obj.UK_idno;
        }

        public override Expression<Func<B_Function_Kind2, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UK_idno == pk;
        }
    }
}
