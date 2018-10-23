using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class GraduatingStudentsStatistic
    {
        public GraduatingStudentsStatistic()
        {
            StudentList = new List<StudentStatus>();
        }


        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }

        public string BASE_DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_ID { get; set; }

        public string DEPARTMENT_NAME { get; set; }
        public string SYSTEM_ID { get; set; }

        public List<StudentStatus> StudentList { get; set; }

    }

    public class StudentStatus
    {
        public string STATUS { get; set; }
        public string GENDER { get; set; }
        public int COUNT { get; set; }
    }
}
