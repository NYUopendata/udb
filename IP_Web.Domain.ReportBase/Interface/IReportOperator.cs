using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportBase.Interface
{
    public interface IReportOperator : IRepository<SBR_REPORT_OPERATOR>
    {
    }

    public interface IReportOperatorLog : IRepository<SBR_REPORT_OPERATOR_LOG>
    {
    }
}
