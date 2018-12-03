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
    public class QaOpenDataStatAuditNotify : RepositoryBase<QA_OPENDATA_STAT_AUDIT_NOTIFY>, IQaOpenDataStatAuditNotify
    {
        public QaOpenDataStatAuditNotify()
         : this(new IPContextFactory())
        {
        }

        public QaOpenDataStatAuditNotify(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, object>> pkFieldExpression => ent => ent.AUDIT_NOTIFY_KEY;

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> GetFilters() => x => x.ACTIVE == "Y";

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_NOTIFY obj) => x => x.AUDIT_NOTIFY_KEY.Equals(obj.AUDIT_NOTIFY_KEY);

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> SearchFiltersByPk(string pk) => x => x.AUDIT_NOTIFY_KEY.Equals(pk);
    }

    public class QaOpenDataStatAuditNotifyLog : RepositoryBase<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG>, IQaOpenDataStatAuditNotifyLog
    {
        public QaOpenDataStatAuditNotifyLog()
         : this(new IPContextFactory())
        {
        }

        public QaOpenDataStatAuditNotifyLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, object>> pkFieldExpression => ent => ent.AUDIT_NOTIFY_KEY;

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> GetFilters() => x => x.ACTIVE == "Y";

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG obj) => x => x.AUDIT_NOTIFY_KEY.Equals(obj.AUDIT_NOTIFY_KEY);

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> SearchFiltersByPk(string pk) => x => x.AUDIT_NOTIFY_KEY.Equals(pk);
    }
}