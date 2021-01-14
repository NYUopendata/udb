using System.Collections.Generic;
using System.Linq;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain
{
    public class IndustryCooperativeResearchProjectReport
    {
        public IReadOnlyCollection<IndustryCooperativeResearchProject> DataList => _dataList.AsReadOnly();
        private List<IndustryCooperativeResearchProject> _dataList { get; set; }

        public IndustryCooperativeResearchProjectReport()
        {
            _dataList = new List<IndustryCooperativeResearchProject>();
        }

        public void AddDataRow(IndustryCooperativeResearchProject data)
        {
            if (!_dataList.Any(x=>x.Year==data.Year && x.UniversityId==data.UniversityId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<IndustryCooperativeResearchProject> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
