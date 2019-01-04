using IP_Web.DataAccess.Heip;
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
    public class EduSystem : RepositoryBase<SYS_HEIP_EDU_SYSTEM>, IEduSystem
	{
        public EduSystem()
          : this(new HeipContextFactory())
        {
        }

        public EduSystem(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_HEIP_EDU_SYSTEM, object>> pkFieldExpression => ent => ent.EDU_SYSTEM_KEY;

        public override Expression<Func<SYS_HEIP_EDU_SYSTEM, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_HEIP_EDU_SYSTEM, bool>> SearchFilters(SYS_HEIP_EDU_SYSTEM obj)
        {
            return x => x.EDU_SYSTEM_KEY == obj.EDU_SYSTEM_KEY;
        }

        public override Expression<Func<SYS_HEIP_EDU_SYSTEM, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.EDU_SYSTEM_KEY == pk;
        }
    }
}