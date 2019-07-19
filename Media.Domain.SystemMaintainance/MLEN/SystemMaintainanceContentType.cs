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
    public class SystemMaintainanceContentType : RepositoryBase<B_Part_Type>, ISystemMaintainanceContentType
	{
        public SystemMaintainanceContentType()
            : this(new MediaContextFactory())
        {
        }

        public SystemMaintainanceContentType(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<B_Part_Type, object>> pkFieldExpression
        {
            get { return ent => ent.PT_idno; }
        }

        public override Expression<Func<B_Part_Type, bool>> GetFilters()
        {
			throw new NotImplementedException();
			//return x => x.ACTIVE.Equals("Y");
		}

        public override Expression<Func<B_Part_Type, bool>> SearchFilters(B_Part_Type obj)
        {
            return x => x.PT_idno == obj.PT_idno;
        }

        public override Expression<Func<B_Part_Type, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.PT_idno.ToString() == pk;
        }
    }
}
