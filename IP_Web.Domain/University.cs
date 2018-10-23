using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;

namespace IP_Web.Domain.Interface
{
    public class University : RepositoryBase<SYS_B_UNIVERSITY>, IUniversity
    {
        public University()
            : this(new IPContextFactory())
        {
        }
        public University(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        protected override Expression<Func<SYS_B_UNIVERSITY, object>> pkFieldExpression
        {
            get{return x => x.UNIVERSITY_KEY;}
        }

        public override Expression<Func<SYS_B_UNIVERSITY, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY, bool>> SearchFilters(SYS_B_UNIVERSITY obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }

    public class UniversityLog : RepositoryBase<SYS_B_UNIVERSITY_LOG>, IUniversityLog
    {
        public UniversityLog()
            : this(new IPContextFactory())
        {
        }
        public UniversityLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        protected override Expression<Func<SYS_B_UNIVERSITY_LOG, object>> pkFieldExpression
        {
            get { return x => x.UNIVERSITY_KEY; }
        }

        public override Expression<Func<SYS_B_UNIVERSITY_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIVERSITY_LOG, bool>> SearchFilters(SYS_B_UNIVERSITY_LOG obj)
        {
            return x => x.UNIVERSITY_KEY == obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<SYS_B_UNIVERSITY_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIVERSITY_KEY == pk;
        }
    }


}
