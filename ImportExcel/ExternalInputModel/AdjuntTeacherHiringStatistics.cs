using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class AdjuntTeacherHiringStatistics
    {
        public string ADJUNT_TEACHER_HIRING_KEY { get; set; }
        public int ADJUNT_TEACHER_HIRING_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string QUALIFICATION { get; set; }
        public string HIRE_TYPE { get; set; }
        public int COUNT { get; set; }
    }
}
