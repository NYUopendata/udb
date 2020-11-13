using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain
{
    public class IntellectualPropertyOperationReport
    {
        public IReadOnlyCollection<IntellectualPropertyOperation> DataList => _dataList.AsReadOnly();
        private List<IntellectualPropertyOperation> _dataList { get; set; }
        public IntellectualPropertyOperationReport()
        {
            _dataList = new List<IntellectualPropertyOperation>();
        }

        public void AddDataRow(IntellectualPropertyOperation data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId && x.KindId == data.KindId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<IntellectualPropertyOperation> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
