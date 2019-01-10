using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQaOpendataStatAuditSignatureService : IService<QaOpendataStatAuditSignatureViewModel, QA_OPENDATA_STAT_AUDIT_SIGNATURE, IQaOpendataStatAuditSignature>
    {
    }
}