using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Student.ServiceLayer.Interface
{
    public interface ISirdJointDualTransnationalDegreeService : IReadOnlyReportService<SirdJointDualTransnationalDegreeViewModel>, IReportTourCard<SirdJointDualTransnationalDegreeViewModel>
    {
    }
}