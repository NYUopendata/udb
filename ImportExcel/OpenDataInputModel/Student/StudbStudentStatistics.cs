using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class StudbStudentStatistics
    {
        public StudbStudentStatistics()
        {
            DetailInfos = new List<DetailInfo>();
        }

        public int Year { get; set; }

        public string DataSource { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public IList<DetailInfo> DetailInfos { get; set; }
    }

    public struct DetailInfo
    {
        public string EdySystemId { get; set; }
        public int Count { get; set; }
    }
}