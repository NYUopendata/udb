using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace IP_Web.Domain.ReportBase
{
    public class ReportDisplay : RepositoryBase<SBR_REPORT_DISPLAY>, IReportDisplay
    {
        protected override Expression<Func<SBR_REPORT_DISPLAY, object>> pkFieldExpression
        {
                get { return ent => ent.REPORT_DISPLAY_KEY; }
        }

        public override Expression<Func<SBR_REPORT_DISPLAY, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_DISPLAY, bool>> SearchFilters(SBR_REPORT_DISPLAY obj)
        {
            return x => x.REPORT_DISPLAY_KEY == obj.REPORT_DISPLAY_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_DISPLAY_KEY == pk;
        }
    }

    public class ReportDisplayLog : RepositoryBase<SBR_REPORT_DISPLAY_LOG>, IReportDisplayLog
    {
        protected override Expression<Func<SBR_REPORT_DISPLAY_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_DISPLAY_KEY; }
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_LOG, bool>> SearchFilters(SBR_REPORT_DISPLAY_LOG obj)
        {
            return x => x.REPORT_DISPLAY_KEY == obj.REPORT_DISPLAY_KEY;
        }

        public override Expression<Func<SBR_REPORT_DISPLAY_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_DISPLAY_KEY == pk;
        }
    }
}
