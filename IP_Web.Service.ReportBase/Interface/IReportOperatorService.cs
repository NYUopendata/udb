using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportOperatorService : IService<ReportOperatorViewModel, SBR_REPORT_OPERATOR, IReportOperator>, IServiceLog<ReportOperatorViewModel, SBR_REPORT_OPERATOR_LOG>
    {
        bool IsReportAuditOperator(string UserKey);
    }
}