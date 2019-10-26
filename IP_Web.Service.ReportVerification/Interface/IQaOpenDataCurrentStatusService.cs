using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQaOpenDataCurrentStatusService : IService<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, IQaOpenDataCurrentStatus>
    {
        Result SendUndoReportNotify(string UniversityId);

        Result GetUniversityAuditCurrentStatus(string UniversityKey);
    }
}