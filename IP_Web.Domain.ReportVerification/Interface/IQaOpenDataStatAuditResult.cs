using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public interface IQaOpenDataStatAuditResult : IRepository<QA_OPENDATA_STAT_AUDIT_RESULT>
    {
    }

    public interface IQaOpenDataStatAuditResultLog : IRepository<QA_OPENDATA_STAT_AUDIT_RESULT_LOG>
    {
    }
}
