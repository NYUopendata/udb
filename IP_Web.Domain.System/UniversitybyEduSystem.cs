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
    public class UniversitybyEduSystem : RepositoryBase<OPENDATA_B_EDU_SCHOOL>, IUniversitybyEduSystem
	{
        public UniversitybyEduSystem()
            : this(new HeipContextFactory())
        {
        }
        public UniversitybyEduSystem(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_B_EDU_SCHOOL, object>> pkFieldExpression
        {
            get
            {
                return x => x.UNIVERSITY_KEY;
            }
        }

        public override Expression<Func<OPENDATA_B_EDU_SCHOOL, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<OPENDATA_B_EDU_SCHOOL, bool>> SearchFilters(OPENDATA_B_EDU_SCHOOL obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<OPENDATA_B_EDU_SCHOOL, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }

}
