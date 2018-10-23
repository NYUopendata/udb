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
    public class CollegeTeacherGroup : RepositoryBase<SYS_B_COL_TEA>, ICollegeTeacherGroup
    {
        public CollegeTeacherGroup()
            : this(new IPContextFactory())
        {
        }
        public CollegeTeacherGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COL_TEA, object>> pkFieldExpression
        {
            get { return x => x.COL_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_COL_TEA, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COL_TEA, bool>> SearchFilters(SYS_B_COL_TEA obj)
        {
            return x => x.COL_TEA_KEY == obj.COL_TEA_KEY;
        }

        public override Expression<Func<SYS_B_COL_TEA, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COL_TEA_KEY == pk;
        }
    }

    public class CollegeTeacherGroupLog : RepositoryBase<SYS_B_COL_TEA_LOG>, ICollegeTeacherGroupLog
    {
        public CollegeTeacherGroupLog()
            : this(new IPContextFactory())
        {
        }
        public CollegeTeacherGroupLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_COL_TEA_LOG, object>> pkFieldExpression
        {
            get { return x => x.COL_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_COL_TEA_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_COL_TEA_LOG, bool>> SearchFilters(SYS_B_COL_TEA_LOG obj)
        {
            return x => x.COL_TEA_KEY == obj.COL_TEA_KEY;
        }

        public override Expression<Func<SYS_B_COL_TEA_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.COL_TEA_KEY == pk;
        }
    }
}
