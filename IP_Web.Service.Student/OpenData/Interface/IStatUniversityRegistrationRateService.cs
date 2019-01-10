using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System.Collections.Generic;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface IStatUniversityRegistrationRateService : IReadOnlyReportService<StatUniversityRegistrationRateViewModel>, IReportBaseSetting, IReportTourCard
    {
        List<StatUniversityRegistrationRateViewModel> GetRegistationRate();
    }
}