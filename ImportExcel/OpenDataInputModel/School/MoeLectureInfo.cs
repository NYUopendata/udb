using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School
{
    public class MoeLectureInfo
    {
        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string PeriodKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string SystemId { get; set; }

        public string SubjectType { get; set; }

        public string CourseType { get; set; }

        public int EachSemesterCount { get; set; }

        public int Between100And199Count { get; set; }

        public int Over200Count { get; set; }
    }
}