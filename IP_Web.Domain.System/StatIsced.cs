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
    public class StatIsced : RepositoryBase<STAT_ISCED>, IStatIsced
    {
        public StatIsced()
          : this(new IPContextFactory())
        {
        }

        public StatIsced(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<STAT_ISCED, object>> pkFieldExpression => ent => ent.ISCED_F_KEY;

        public override Expression<Func<STAT_ISCED, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<STAT_ISCED, bool>> SearchFilters(STAT_ISCED obj)
        {
            return x => x.ISCED_F_KEY == obj.ISCED_F_KEY;
        }

        public override Expression<Func<STAT_ISCED, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.ISCED_F_KEY == pk;
        }
    }
}