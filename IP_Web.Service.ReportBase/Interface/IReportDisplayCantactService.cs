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
    public interface IReportDisplayCantactService : IService<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT, IReportDisplayContact>, IServiceLog<ReportDisplayContactViewModel, SBR_REPORT_DISPLAY_CONTACT_LOG>
    {
    }
}
