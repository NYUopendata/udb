using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Research.OpenData.ViewModel;

namespace IP_Web.Service.Research.OpenData.Interface
{
    public interface ISirdIndustryCooperativeResearchProjectReportViewService : IReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}