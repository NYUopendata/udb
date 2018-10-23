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
    public class UniversityDetail : RepositoryBase<SYS_B_UNIVERSITY_DETAIL>, IUniversityDetail
    {
        public UniversityDetail()
            : this(new IPContextFactory())
        {
        }
        public UniversityDetail(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIVERSITY_DETAIL, object>> pkFieldExpression
        {
            get { return x => x.DETAIL_KEY; }
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL, bool>> SearchFilters(SYS_B_UNIVERSITY_DETAIL obj)
        {
            return x => x.DETAIL_KEY == obj.DETAIL_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DETAIL_KEY == pk;
        }
    }

    public class UniversityDetailLog : RepositoryBase<SYS_B_UNIVERSITY_DETAIL_LOG>, IUniversityDetailLog
    {
        public UniversityDetailLog()
            : this(new IPContextFactory())
        {
        }
        public UniversityDetailLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIVERSITY_DETAIL_LOG, object>> pkFieldExpression
        {
            get { return x => x.DETAIL_KEY; }
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL_LOG, bool>> SearchFilters(SYS_B_UNIVERSITY_DETAIL_LOG obj)
        {
            return x => x.DETAIL_KEY == obj.DETAIL_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY_DETAIL_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DETAIL_KEY == pk;
        }
    }
}
