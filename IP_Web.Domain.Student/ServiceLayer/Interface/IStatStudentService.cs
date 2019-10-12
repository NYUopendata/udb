using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.Domain.Entities.ReportDefinition.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Student.ServiceLayer.Interface
{
    public interface IStatStudentService : IReadOnlyReportService<StatStudentViewModel>, IReportTourCard<StatStudentViewModel>, IReportDefinitionCollection
    {
    }
}