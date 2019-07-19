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
    public class SystemMaintainanceIdentity : RepositoryBase<B_Project_Rank>, ISystemMaintainanceIdentity
	{
        public SystemMaintainanceIdentity()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceIdentity(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Project_Rank, object>> pkFieldExpression
        {
            get { return ent => ent.PR_idno; }
        }

        public override Expression<Func<B_Project_Rank, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Project_Rank, bool>> SearchFilters(B_Project_Rank obj)
        {
            return x => x.PR_idno == obj.PR_idno;
        }

        public override Expression<Func<B_Project_Rank, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PR_idno.ToString() == pk;
        }
    }
}
