using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportOperatorService : IService<ReportOperatorViewModel, SBR_REPORT_OPERATOR, IReportOperator>, IServiceLog<ReportOperatorViewModel, SBR_REPORT_OPERATOR_LOG>
    {
        bool IsReportAuditOperator(string ControllerName, string UserKey);
    }
}