using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;

namespace IP_Web.Service.ReportBase.Interface
{
    public interface IReportDisplayFormService : IService<ReportDisplayFormViewModel, SBR_REPORT_DISPLAY_FORM, IReportDisplayForm>
    {       
        string GroupType { get; }
        string GetReportName(string ControllerName);
    }
}