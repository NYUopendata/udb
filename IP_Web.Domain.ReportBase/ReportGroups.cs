using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportBase
{
    public class ReportGroup : RepositoryBase<SBR_REPORT_GROUP>, IReportGroup
    {
        protected override Expression<Func<SBR_REPORT_GROUP, object>> pkFieldExpression
        {
                get { return ent => ent.REPORT_GROUP_KEY; }
        }

        public ReportGroup()
            : this(new IPContextFactory())
        {

        }
        public ReportGroup(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }
        public override Expression<Func<SBR_REPORT_GROUP, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }
        public override Expression<Func<SBR_REPORT_GROUP, bool>> SearchFilters(SBR_REPORT_GROUP update)
        {
            return x => x.REPORT_GROUP_KEY == update.REPORT_GROUP_KEY;
        }

        public override Expression<Func<SBR_REPORT_GROUP, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_GROUP_KEY == pk;
        }
    }

    public class ReportGroupLog: RepositoryBase<SBR_REPORT_GROUP_LOG>
    {
        public ReportGroupLog()
            : this(new IPContextFactory())
        {
        }
        public ReportGroupLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<SBR_REPORT_GROUP_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_GROUP_KEY; }
        }

        public override Expression<Func<SBR_REPORT_GROUP_LOG, bool>> GetFilters()
        {
            
            return x => x.ACTIVE == "Y";
        }
        public override Expression<Func<SBR_REPORT_GROUP_LOG, bool>> SearchFilters(SBR_REPORT_GROUP_LOG update)
        {
            return x => x.REPORT_GROUP_KEY == update.REPORT_GROUP_KEY;
        }

        public override Expression<Func<SBR_REPORT_GROUP_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_GROUP_KEY == pk;
        }
    }
}
