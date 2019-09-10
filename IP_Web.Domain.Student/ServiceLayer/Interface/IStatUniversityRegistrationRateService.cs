using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;

namespace IP_Web.Domain.Student.ServiceLayer.Interface
{
    public interface IStatUniversityRegistrationRateService : IReadOnlyReportService<StatUniversityRegistrationRateViewModel>, IReportTourCard<StatUniversityRegistrationRateViewModel>
    {
        List<StatUniversityRegistrationRateViewModel> GetRegistationRate();
    }
}