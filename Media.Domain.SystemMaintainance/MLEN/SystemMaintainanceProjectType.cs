using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using Media.Domain.SystemMaintainance.MLEN.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.MLEN
{
    public class SystemMaintainanceProjectType : RepositoryBase<B_Part_Project>, ISystemMaintainanceProjectType
	{
        public SystemMaintainanceProjectType()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceProjectType(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Part_Project, object>> pkFieldExpression
        {
            get { return ent => ent.PT_idno; }
        }

        public override Expression<Func<B_Part_Project, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Part_Project, bool>> SearchFilters(B_Part_Project obj)
        {
            return x => x.PT_idno == obj.PT_idno;
        }

        public override Expression<Func<B_Part_Project, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PT_idno.ToString() == pk;
        }
    }
}
