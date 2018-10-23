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
    public class UniversityMtl : RepositoryBase<SBRD_UNIVERSITY_MTL>, IUniversityMtl
    {
        public UniversityMtl()
            : this(new IPContextFactory())
        {
        }
        public UniversityMtl(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRD_UNIVERSITY_MTL, object>> pkFieldExpression
        {
            get
            {
                return x => x.UNIVERSITY_KEY;
            }
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL, bool>> SearchFilters(SBRD_UNIVERSITY_MTL obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }

    public class UniversityMtlLog : RepositoryBase<SBRD_UNIVERSITY_MTL_LOG>, IUniversityMtlLog
    {
        public UniversityMtlLog()
            : this(new IPContextFactory())
        {
        }
        public UniversityMtlLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBRD_UNIVERSITY_MTL_LOG, object>> pkFieldExpression
        {
            get
            {
                return x => x.UNIVERSITY_KEY;
            }
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL_LOG, bool>> SearchFilters(SBRD_UNIVERSITY_MTL_LOG obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<SBRD_UNIVERSITY_MTL_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }
}
