using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQaOpenDataStatFormAuditService : IService<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, IQaOpenDataStatAuditForm>
    {
        List<QaOpenDataStatFormAuditViewModel> GetProcessingAuditForm(string UserKey);

        string CreateUndoReportContent(string UnitId);

        int UndoReportListCount { get; }
    }
}