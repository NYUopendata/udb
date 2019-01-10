using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System.Collections.Generic;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportGroupService : IService<ReportGroupViewModel, SBR_REPORT_GROUP, IReportGroup>, IServiceLog<ReportGroupViewModel, SBR_REPORT_GROUP_LOG>
    {
        List<ReportGroupViewModel> GetReportGroupList(string GroupId);
    }
}