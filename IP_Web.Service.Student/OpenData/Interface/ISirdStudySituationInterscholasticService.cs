using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Student.OpenData.ViewModel;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface ISirdStudySituationInterscholasticService : IReadOnlyReportService<SirdStudySituationInterscholasticViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}