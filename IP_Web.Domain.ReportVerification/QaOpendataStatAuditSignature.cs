using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Domain.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification
{
    public class QaOpendataStatAuditSignature : RepositoryBase<QA_OPENDATA_STAT_AUDIT_SIGNATURE>, IQaOpendataStatAuditSignature
    {
        public QaOpendataStatAuditSignature()
            : this(new IPContextFactory())
        {
        }

        public QaOpendataStatAuditSignature(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, object>> pkFieldExpression
        {
            get { return ent => ent.AUDIT_SIGNATURE_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public bool HasSignatureFile(string universityKey)
        {
            string key = "-";
            if (GetAll().Any(x => x.UNIVERSITY_KEY.Equals(universityKey) && x.ENTITY_STATUS.Equals("Processing")))
                key = GetSingle(x => x.UNIVERSITY_KEY.Equals(universityKey) && x.ENTITY_STATUS.Equals("Processing")).AUDIT_SIGNATURE_KEY;
            SysFile file = new SysFile();
            return file.HasSignatureFile(x => x.DATA_KEY.Equals(key));
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE obj)
        {
            return x => x.AUDIT_SIGNATURE_KEY == obj.AUDIT_SIGNATURE_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.AUDIT_SIGNATURE_KEY == pk;
        }
    }

    public class QaOpendataStatAuditSignatureLog : RepositoryBase<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG>, IQaOpendataStatAuditSignatureLog
    {
        public QaOpendataStatAuditSignatureLog()
            : this(new IPContextFactory())
        {
        }

        public QaOpendataStatAuditSignatureLog(IDbContextFactory repositoryContext)
            : base(repositoryContext)
        {
        }

        protected override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, object>> pkFieldExpression
        {
            get { return ent => ent.AUDIT_SIGNATURE_KEY; }
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> GetFilters()
        {
            return x => x.ACTIVE == "Y";
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG obj)
        {
            return x => x.AUDIT_SIGNATURE_KEY == obj.AUDIT_SIGNATURE_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFiltersByPk(string pk)
        {
            return x => x.AUDIT_SIGNATURE_KEY == pk;
        }
    }
}