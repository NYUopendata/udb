using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Template;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQaOpenDataCurrentStatusService : IService<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, IQaOpenDataCurrentStatus>
    {
        Result SendUndoReportNotify(string UniversityId);

        Result GetUniversityAuditCurrentStatus(string UniversityKey);
    }
}