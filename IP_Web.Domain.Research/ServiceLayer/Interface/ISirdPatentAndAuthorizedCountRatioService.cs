using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Research.ServiceLayer.Interface
{
    public interface ISirdPatentAndAuthorizedCountRatioService : IReadOnlyReportService<SirdPatentAndAuthorizedCountRatioViewModel>, IReportTourCard<SirdPatentAndAuthorizedCountRatioViewModel>
    {
    }
}