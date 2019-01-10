using IP_Web.Damain.Service.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;

namespace IP_Web.Service.Research.OpenData.Interface
{
    public interface ISirdIndustryCooperativeResearchProjectReportViewService : IReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}