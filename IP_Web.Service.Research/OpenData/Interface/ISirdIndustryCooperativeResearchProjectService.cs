using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;

namespace IP_Web.Service.Research.OpenData.Interface
{
    public interface ISirdIndustryCooperativeResearchProjectReportViewService : IReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}