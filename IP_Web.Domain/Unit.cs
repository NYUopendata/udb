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
    public class Unit : RepositoryBase<SYS_B_UNIT>, IUnit
    {
        public Unit()
            : this(new IPContextFactory())
        {
        }
        public Unit(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIT, object>> pkFieldExpression
        {
            get { return x => x.UNIT_KEY; }
        }

        public override Expression<Func<SYS_B_UNIT, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIT, bool>> SearchFilters(SYS_B_UNIT obj)
        {
            return x => x.UNIT_KEY == obj.UNIT_KEY;
        }

        public override Expression<Func<SYS_B_UNIT, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIT_KEY == pk;
        }
    }

    public class UnitLog : RepositoryBase<SYS_B_UNIT_LOG>, IUnitLog
    {
        public UnitLog()
            : this(new IPContextFactory())
        {
        }
        public UnitLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SYS_B_UNIT_LOG, object>> pkFieldExpression
        {
            get { return x => x.UNIT_KEY; }
        }

        public override Expression<Func<SYS_B_UNIT_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SYS_B_UNIT_LOG, bool>> SearchFilters(SYS_B_UNIT_LOG obj)
        {
            return x => x.UNIT_KEY == obj.UNIT_KEY;
        }

        public override Expression<Func<SYS_B_UNIT_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.UNIT_KEY == pk;
        }
    }
}
