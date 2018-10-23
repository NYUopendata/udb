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
    public class CollegeGroup : RepositoryBase<SYS_B_COLLEGE_GROUP>, ICollegeGroup
    {
        public CollegeGroup()
            : this(new IPContextFactory())
        {
        }
        public CollegeGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COLLEGE_GROUP, object>> pkFieldExpression
        {
            get { return x => x.COLLEGE_GROUP_KEY; }
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP, bool>> SearchFilters(SYS_B_COLLEGE_GROUP obj)
        {
            return x => x.COLLEGE_GROUP_KEY == obj.COLLEGE_GROUP_KEY;
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COLLEGE_GROUP_KEY == pk;
        }
    }

    public class CollegeGroupLog : RepositoryBase<SYS_B_COLLEGE_GROUP_LOG>, ICollegeGroupLog
    {
        public CollegeGroupLog()
            : this(new IPContextFactory())
        {
        }
        public CollegeGroupLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COLLEGE_GROUP_LOG, object>> pkFieldExpression
        {
            get { return x => x.COLLEGE_GROUP_KEY; }
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP_LOG, bool>> SearchFilters(SYS_B_COLLEGE_GROUP_LOG obj)
        {
            return x => x.COLLEGE_GROUP_KEY == obj.COLLEGE_GROUP_KEY;
        }

        public override Expression<Func<SYS_B_COLLEGE_GROUP_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COLLEGE_GROUP_KEY == pk;
        }
    }
}
