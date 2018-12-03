using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public interface IQaOpenDataStatAuditNotify : IRepository<QA_OPENDATA_STAT_AUDIT_NOTIFY>
    {
    }

    public interface IQaOpenDataStatAuditNotifyLog : IRepository<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG>
    {
    }
}