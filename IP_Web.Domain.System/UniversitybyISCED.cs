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
    public class UniversitybyISCED : RepositoryBase<OPENDATA_B_CLASS_SCHOOL>, IUniversitybyISCED
	{
        public UniversitybyISCED()
            : this(new HeipContextFactory())
        {
        }
        public UniversitybyISCED(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<OPENDATA_B_CLASS_SCHOOL, object>> pkFieldExpression
        {
            get
            {
                return x => x.UNIVERSITY_KEY;
            }
        }

        public override Expression<Func<OPENDATA_B_CLASS_SCHOOL, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<OPENDATA_B_CLASS_SCHOOL, bool>> SearchFilters(OPENDATA_B_CLASS_SCHOOL obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<OPENDATA_B_CLASS_SCHOOL, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }

}
