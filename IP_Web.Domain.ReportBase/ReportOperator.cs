using IP_Web.DataAccess.IP;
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
    public class ReportOperator : RepositoryBase<SBR_REPORT_OPERATOR>, IReportOperator
    {
        protected override Expression<Func<SBR_REPORT_OPERATOR, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_OPERATOR_KEY; }
        }

        public override Expression<Func<SBR_REPORT_OPERATOR, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_OPERATOR, bool>> SearchFilters(SBR_REPORT_OPERATOR obj)
        {
            return x => x.REPORT_OPERATOR_KEY == obj.REPORT_OPERATOR_KEY;
        }

        public override Expression<Func<SBR_REPORT_OPERATOR, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_OPERATOR_KEY == pk;
        }
    }

    public class ReportOperatorLog : RepositoryBase<SBR_REPORT_OPERATOR_LOG>, IReportOperatorLog
    {
        protected override Expression<Func<SBR_REPORT_OPERATOR_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.REPORT_OPERATOR_KEY; }
        }

        public override Expression<Func<SBR_REPORT_OPERATOR_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<SBR_REPORT_OPERATOR_LOG, bool>> SearchFilters(SBR_REPORT_OPERATOR_LOG obj)
        {
            return x => x.REPORT_OPERATOR_KEY == obj.REPORT_OPERATOR_KEY;
        }

        public override Expression<Func<SBR_REPORT_OPERATOR_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.REPORT_OPERATOR_KEY == pk;
        }
    }
}
