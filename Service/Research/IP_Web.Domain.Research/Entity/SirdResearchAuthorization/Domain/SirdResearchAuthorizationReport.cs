using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SirdResearchAuthorization.Domain
{
    public class SirdResearchAuthorizationReport
    {
        public IReadOnlyCollection<SirdResearchAuthorization> DataList => _dataList.AsReadOnly();
        private List<SirdResearchAuthorization> _dataList { get; set; }
        public SirdResearchAuthorizationReport()
        {
            _dataList = new List<SirdResearchAuthorization>();
        }

        public void AddDataRow(SirdResearchAuthorization data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<SirdResearchAuthorization> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
