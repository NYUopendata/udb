using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System
{
    public class SwipEntity : RepositoryBase<SWIP_ENTITY>, ISwipEntity
    {
        public SwipEntity()
            : this(new IPContextFactory())
        {
        }

        public SwipEntity(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SWIP_ENTITY, object>> pkFieldExpression
        {
            get { return ent => ent.ENTITY_KEY; }
        }

        public override Expression<Func<SWIP_ENTITY, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SWIP_ENTITY, bool>> SearchFilters(SWIP_ENTITY obj)
        {
            return x => x.ENTITY_KEY == obj.ENTITY_KEY;
        }

        public override Expression<Func<SWIP_ENTITY, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.ENTITY_KEY == pk;
        }
    }
}
