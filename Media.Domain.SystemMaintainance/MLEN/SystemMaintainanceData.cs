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
    public class SystemMaintainanceData : RepositoryBase<B_Project_Data>, ISystemMaintainanceData
	{
        public SystemMaintainanceData()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceData(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Project_Data, object>> pkFieldExpression
        {
            get { return ent => ent.PG_idno; }
        }

        public override Expression<Func<B_Project_Data, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Project_Data, bool>> SearchFilters(B_Project_Data obj)
        {
            return x => x.PG_idno == obj.PG_idno;
        }

        public override Expression<Func<B_Project_Data, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PG_idno.ToString() == pk;
        }
    }
}
