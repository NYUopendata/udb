using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportVerification.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification
{
    public class QaOpenDataStatAuditResult : RepositoryBase<QA_OPENDATA_STAT_AUDIT_RESULT>, IQaOpenDataStatAuditResult
    {
        public QaOpenDataStatAuditResult()
            : this(new IPContextFactory())
        {

        }
        public QaOpenDataStatAuditResult(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, object>> pkFieldExpression
        {
            get { return ent => ent.AUDIT_RESULT_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_RESULT obj)
        {
            return x => x.AUDIT_RESULT_KEY == obj.AUDIT_RESULT_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.AUDIT_RESULT_KEY == pk;
        }
    }

    public class QaOpenDataStatAuditResultLog : RepositoryBase<QA_OPENDATA_STAT_AUDIT_RESULT_LOG>, IQaOpenDataStatAuditResultLog
    {
        public QaOpenDataStatAuditResultLog()
            : this(new IPContextFactory())
        {

        }
        public QaOpenDataStatAuditResultLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.AUDIT_RESULT_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_RESULT_LOG obj)
        {
            return x => x.AUDIT_RESULT_KEY == obj.AUDIT_RESULT_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.AUDIT_RESULT_KEY == pk;
        }
    }
}
