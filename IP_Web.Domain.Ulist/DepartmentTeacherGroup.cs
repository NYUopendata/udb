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
    public class DepartmentTeacherGroup: RepositoryBase<SYS_B_DEP_TEA>, IDepartmentTeacherGroup
    {
        
        public DepartmentTeacherGroup()
            : this(new IPContextFactory())
        {
        }
        public DepartmentTeacherGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEP_TEA, object>> pkFieldExpression
        {
            get { return x => x.DEP_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_DEP_TEA, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEP_TEA, bool>> SearchFilters(SYS_B_DEP_TEA obj)
        {
            return x => x.DEP_TEA_KEY == obj.DEP_TEA_KEY;
        }

        public override Expression<Func<SYS_B_DEP_TEA, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEP_TEA_KEY == pk;
        }
    }
    public class DepartmentTeacherGroupLog : RepositoryBase<SYS_B_DEP_TEA_LOG>, IDepartmentTeacherGroupLog
    {

        public DepartmentTeacherGroupLog()
            : this(new IPContextFactory())
        {
        }
        public DepartmentTeacherGroupLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEP_TEA_LOG, object>> pkFieldExpression
        {
            get { return x => x.DEP_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_DEP_TEA_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEP_TEA_LOG, bool>> SearchFilters(SYS_B_DEP_TEA_LOG obj)
        {
            return x => x.DEP_TEA_KEY == obj.DEP_TEA_KEY;
        }

        public override Expression<Func<SYS_B_DEP_TEA_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEP_TEA_KEY == pk;
        }
    }
}
