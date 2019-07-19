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
    public class SystemMaintainanceGroup : RepositoryBase<B_Project_Group>, ISystemMaintainanceGroup
	{
        public SystemMaintainanceGroup()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Project_Group, object>> pkFieldExpression
        {
            get { return ent => ent.PG_idno; }
        }

        public override Expression<Func<B_Project_Group, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Project_Group, bool>> SearchFilters(B_Project_Group obj)
        {
            return x => x.PG_idno == obj.PG_idno;
        }

        public override Expression<Func<B_Project_Group, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PG_idno.ToString() == pk;
        }
    }
}
