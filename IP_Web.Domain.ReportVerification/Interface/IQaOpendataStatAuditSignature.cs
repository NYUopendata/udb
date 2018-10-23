using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public interface IQaOpendataStatAuditSignature : IRepository<QA_OPENDATA_STAT_AUDIT_SIGNATURE>
    {
        bool HasSignatureFile(string universityKey);
    }

    public interface IQaOpendataStatAuditSignatureLog : IRepository<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG>
    {
    }
}
