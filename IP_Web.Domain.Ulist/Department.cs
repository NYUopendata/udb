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
    public class Department : RepositoryBase<SYS_B_DEPARTMENT>, IDepartment
    {
        public Department()
            : this(new IPContextFactory())
        {
        }
        public Department(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEPARTMENT, object>> pkFieldExpression
        {
            get { return x => x.DEPARTMENT_KEY; }
        }

        public override Expression<Func<SYS_B_DEPARTMENT, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEPARTMENT, bool>> SearchFilters(SYS_B_DEPARTMENT obj)
        {
            return x => x.DEPARTMENT_KEY == obj.DEPARTMENT_KEY;
        }

        public override Expression<Func<SYS_B_DEPARTMENT, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEPARTMENT_KEY == pk;
        }
    }

    public class DepartmentLog : RepositoryBase<SYS_B_DEPARTMENT_LOG>, IDepartmentLog
    {
        public DepartmentLog()
            : this(new IPContextFactory())
        {
        }
        public DepartmentLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_DEPARTMENT_LOG, object>> pkFieldExpression
        {
            get { return x => x.DEPARTMENT_KEY; }
        }

        public override Expression<Func<SYS_B_DEPARTMENT_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_DEPARTMENT_LOG, bool>> SearchFilters(SYS_B_DEPARTMENT_LOG obj)
        {
            return x => x.DEPARTMENT_KEY == obj.DEPARTMENT_KEY;
        }

        public override Expression<Func<SYS_B_DEPARTMENT_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.DEPARTMENT_KEY == pk;
        }
    }
}
