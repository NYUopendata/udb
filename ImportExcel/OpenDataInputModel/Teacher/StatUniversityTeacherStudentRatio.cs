using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class StatUniversityTeacherStudentRatio
    {
        public string DataSource { get; set; }
        public int Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public int StudentCount { get; set; }

        public int TeacherCount { get; set; }

        public decimal Ratio { get; set; }
    }
}