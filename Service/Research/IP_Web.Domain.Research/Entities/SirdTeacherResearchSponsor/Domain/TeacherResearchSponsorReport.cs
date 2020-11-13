using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdTeacherResearchSponsor.Domain
{
    public class TeacherResearchSponsorReport
    {
        public IReadOnlyCollection<TeacherResearchSponsor> DataList => _dataList.AsReadOnly();
        private List<TeacherResearchSponsor> _dataList { get; set; }
        public TeacherResearchSponsorReport()
        {
            _dataList = new List<TeacherResearchSponsor>();
        }

        public void AddDataRow(TeacherResearchSponsor data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<TeacherResearchSponsor> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
