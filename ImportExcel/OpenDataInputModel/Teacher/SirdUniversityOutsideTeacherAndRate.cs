using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class SirdUniversityOutsideTeacherAndRate
    {
        public SirdUniversityOutsideTeacherAndRate()
        {
            TeacherCountList = new List<TeacherCount>();
        }

        public string Period { get; set; }

        public string DataSource { get; set; }
        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public List<TeacherCount> TeacherCountList { get; set; }
    }

    public class TeacherCount
    {
        public string TeacherType { get; set; }

        public string ContractRank { get; set; }

        public int Count { get; set; }
    }
}