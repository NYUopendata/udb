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
    public class AreaSchool : RepositoryBase<OPENDATA_B_AREA_SCHOOL>, IAreaSchool
	{
        public AreaSchool()
          : this(new HeipContextFactory())
        {
        }

        public AreaSchool(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_B_AREA_SCHOOL, object>> pkFieldExpression => ent => ent.UNIVERSITY_KEY;

        public override Expression<Func<OPENDATA_B_AREA_SCHOOL, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<OPENDATA_B_AREA_SCHOOL, bool>> SearchFilters(OPENDATA_B_AREA_SCHOOL obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<OPENDATA_B_AREA_SCHOOL, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }
}