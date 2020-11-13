using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdResearchAuthorization.Domain
{
    public class ResearchAuthorizationReport
    {
        public IReadOnlyCollection<ResearchAuthorization> DataList => _dataList.AsReadOnly();
        private List<ResearchAuthorization> _dataList { get; set; }
        public ResearchAuthorizationReport()
        {
            _dataList = new List<ResearchAuthorization>();
        }

        public void AddDataRow(ResearchAuthorization data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<ResearchAuthorization> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
