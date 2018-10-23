using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public interface IQaOpenDataStatAuditForm : IRepository<QA_OPENDATA_STAT_AUDIT_FORM>
    {
    }

    public interface IQaOpenDataStatFormLog : IRepository<QA_OPENDATA_STAT_AUDIT_FORM_LOG>
    {
    }
}
