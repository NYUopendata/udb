using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.ReportVerification.ViewModel;
using System.Collections.Generic;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQaOpenDataStatFormAuditService : IService<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, IQaOpenDataStatAuditForm>
    {
        List<QaOpenDataStatFormAuditViewModel> GetProcessingAuditForm(string UserKey);

        string CreateUndoReportContent(string UnitId);

        int UndoReportListCount { get; }
    }
}