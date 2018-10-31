using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class StatUniversityTeacherType
    {
        public StatUniversityTeacherType()
        {
            TeacherPostionList = new List<TeacherPostion>();
        }

        public string Period { get; set; }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public List<TeacherPostion> TeacherPostionList { get; set; }
    }

    public class TeacherPostion
    {
        public string Postion { get; set; }

        public string TeacherKind { get; set; }

        public int Count { get; set; }
    }
}