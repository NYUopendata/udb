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
    public class SchoolSystem : RepositoryBase<SYS_B_DEP_DET>, ISchoolSystem
    {
        public SchoolSystem()
            : this(new IPContextFactory())
        {
        }
        public SchoolSystem(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEP_DET, object>> pkFieldExpression
        {
            get { return x => x.DEP_DET_KEY; }
        }

        public override Expression<Func<SYS_B_DEP_DET, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEP_DET, bool>> SearchFilters(SYS_B_DEP_DET obj)
        {
            return x => x.DEP_DET_KEY == obj.DEP_DET_KEY;
        }

        public override Expression<Func<SYS_B_DEP_DET, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEP_DET_KEY == pk;
        }
    }

    public class SchoolSystemLog : RepositoryBase<SYS_B_DEP_DET_LOG>, ISchoolSystemLog
    {
        public SchoolSystemLog()
            : this(new IPContextFactory())
        {
        }
        public SchoolSystemLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEP_DET_LOG, object>> pkFieldExpression
        {
            get { return x => x.DEP_DET_KEY; }
        }

        public override Expression<Func<SYS_B_DEP_DET_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEP_DET_LOG, bool>> SearchFilters(SYS_B_DEP_DET_LOG obj)
        {
            return x => x.DEP_DET_KEY == obj.DEP_DET_KEY;
        }

        public override Expression<Func<SYS_B_DEP_DET_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEP_DET_KEY == pk;
        }
    }
}
