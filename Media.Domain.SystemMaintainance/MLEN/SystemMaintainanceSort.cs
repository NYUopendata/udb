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
    public class SystemMaintainanceSort : RepositoryBase<B_Project_Sort>, ISystemMaintainanceSort
	{
        public SystemMaintainanceSort()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceSort(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Project_Sort, object>> pkFieldExpression
        {
            get { return ent => ent.PS_idno; }
        }

        public override Expression<Func<B_Project_Sort, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Project_Sort, bool>> SearchFilters(B_Project_Sort obj)
        {
            return x => x.PS_idno == obj.PS_idno;
        }

        public override Expression<Func<B_Project_Sort, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PS_idno.ToString() == pk;
        }
    }
}
