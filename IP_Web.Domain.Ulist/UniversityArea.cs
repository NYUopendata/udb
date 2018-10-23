using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain
{
    public class UniversityArea : RepositoryBase<SYS_B_UNIVERSITY_AREA>, IUniversityArea
    {
        public UniversityArea()
            : this(new IPContextFactory())
        {
        }
        public UniversityArea(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIVERSITY_AREA, object>> pkFieldExpression
        {
            get { return x => x.UNIVERSITY_AREA_KEY; }
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA, bool>> SearchFilters(SYS_B_UNIVERSITY_AREA obj)
        {
            return x => x.UNIVERSITY_AREA_KEY == obj.UNIVERSITY_AREA_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_AREA_KEY == pk;
        }
    }
    public class UniversityAreaLog : RepositoryBase<SYS_B_UNIVERSITY_AREA_LOG>, IUniversityAreaLog
    {
        public UniversityAreaLog()
            : this(new IPContextFactory())
        {
        }
        public UniversityAreaLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIVERSITY_AREA_LOG, object>> pkFieldExpression
        {
            get { return x => x.UNIVERSITY_AREA_KEY; }
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA_LOG, bool>> SearchFilters(SYS_B_UNIVERSITY_AREA_LOG obj)
        {
            return x => x.UNIVERSITY_AREA_KEY == obj.UNIVERSITY_AREA_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY_AREA_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_AREA_KEY == pk;
        }
    }
}
