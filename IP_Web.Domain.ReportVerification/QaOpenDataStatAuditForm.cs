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
    public class QaOpenDataStatAuditForm : RepositoryBase<QA_OPENDATA_STAT_AUDIT_FORM>, IQaOpenDataStatAuditForm
    {
        public QaOpenDataStatAuditForm()
            : this(new IPContextFactory())
        {

        }
        public QaOpenDataStatAuditForm(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, object>> pkFieldExpression
        {
            get { return ent => ent.QA_OPENDATA_STAT_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_FORM obj)
        {
            return x => x.QA_OPENDATA_STAT_KEY == obj.QA_OPENDATA_STAT_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QA_OPENDATA_STAT_KEY == pk;
        }
    }

    public class QaOpenDataStatFormLog : RepositoryBase<QA_OPENDATA_STAT_AUDIT_FORM_LOG>, IQaOpenDataStatFormLog
    {
        public QaOpenDataStatFormLog()
            : this(new IPContextFactory())
        {

        }
        public QaOpenDataStatFormLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.QA_OPENDATA_STAT_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_FORM_LOG obj)
        {
            return x => x.QA_OPENDATA_STAT_KEY == obj.QA_OPENDATA_STAT_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.QA_OPENDATA_STAT_KEY == pk;
        }
    }
}
