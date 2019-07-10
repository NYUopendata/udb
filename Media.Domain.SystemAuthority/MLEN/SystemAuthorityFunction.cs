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
    public class SystemAuthorityFunction : RepositoryBase<B_Function_Data>, ISystemAuthorityFunction
	{
        public SystemAuthorityFunction()
            : this(new MediaContextFactory())
        {
        }

        public SystemAuthorityFunction(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Function_Data, object>> pkFieldExpression
        {
            get { return ent => ent.FD_idno; }
        }

        public override Expression<Func<B_Function_Data, bool>> GetFilters()
        {
			//return x => x.ACTIVE.Equals("Y");
			throw new NotImplementedException();
		}

        public override Expression<Func<B_Function_Data, bool>> SearchFilters(B_Function_Data obj)
        {
            return x => x.FD_idno == obj.FD_idno;
        }

        public override Expression<Func<B_Function_Data, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.FD_idno == pk;
        }
    }
}
