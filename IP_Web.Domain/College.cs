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
    public class College : RepositoryBase<SYS_B_COLLEGE>, ICollege
    {
        public College()
            : this(new IPContextFactory())
        {
        }
        public College(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COLLEGE, object>> pkFieldExpression
        {
            get { return x => x.COLLEGE_KEY; }
        }

        public override Expression<Func<SYS_B_COLLEGE, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COLLEGE, bool>> SearchFilters(SYS_B_COLLEGE obj)
        {
            return x => x.COLLEGE_KEY == obj.COLLEGE_KEY;
        }

        public override Expression<Func<SYS_B_COLLEGE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COLLEGE_KEY == pk;
        }
    }

    public class CollegeLog : RepositoryBase<SYS_B_COLLEGE_LOG>, ICollegeLog
    {
        public CollegeLog()
            : this(new IPContextFactory())
        {
        }
        public CollegeLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COLLEGE_LOG, object>> pkFieldExpression
        {
            get { return x => x.COLLEGE_KEY; }
        }

        public override Expression<Func<SYS_B_COLLEGE_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COLLEGE_LOG, bool>> SearchFilters(SYS_B_COLLEGE_LOG obj)
        {
            return x => x.COLLEGE_KEY == obj.COLLEGE_KEY;
        }

        public override Expression<Func<SYS_B_COLLEGE_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COLLEGE_KEY == pk;
        }
    }
}
