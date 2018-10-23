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
    public class UnitTeacherGroup : RepositoryBase<SYS_B_UNI_TEA>, IUnitTeacherGroup
    {
        public UnitTeacherGroup()
            : this(new IPContextFactory())
        {
        }
        public UnitTeacherGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNI_TEA, object>> pkFieldExpression
        {
            get { return x => x.UNI_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_UNI_TEA, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNI_TEA, bool>> SearchFilters(SYS_B_UNI_TEA obj)
        {
            return x => x.UNI_TEA_KEY == obj.UNI_TEA_KEY;
        }

        public override Expression<Func<SYS_B_UNI_TEA, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNI_TEA_KEY == pk;
        }
    }

    public class UnitTeacherGroupLog : RepositoryBase<SYS_B_UNI_TEA_LOG>, IUnitTeacherGroupLog
    {
        public UnitTeacherGroupLog()
            : this(new IPContextFactory())
        {
        }
        public UnitTeacherGroupLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNI_TEA_LOG, object>> pkFieldExpression
        {
            get { return x => x.UNI_TEA_KEY; }
        }

        public override Expression<Func<SYS_B_UNI_TEA_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNI_TEA_LOG, bool>> SearchFilters(SYS_B_UNI_TEA_LOG obj)
        {
            return x => x.UNI_TEA_KEY == obj.UNI_TEA_KEY;
        }

        public override Expression<Func<SYS_B_UNI_TEA_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNI_TEA_KEY == pk;
        }
    }
}
