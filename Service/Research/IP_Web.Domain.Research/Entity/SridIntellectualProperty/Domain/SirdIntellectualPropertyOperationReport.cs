using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SridIntellectualProperty.Domain
{
    public class SirdIntellectualPropertyOperationReport
    {
        public IReadOnlyCollection<SirdIntellectualPropertyOperation> DataList => _dataList.AsReadOnly();
        private List<SirdIntellectualPropertyOperation> _dataList { get; set; }
        public SirdIntellectualPropertyOperationReport()
        {
            _dataList = new List<SirdIntellectualPropertyOperation>();
        }

        public void AddDataRow(SirdIntellectualPropertyOperation data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId && x.KindId == data.KindId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<SirdIntellectualPropertyOperation> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
