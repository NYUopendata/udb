using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class CompulsoryCourseCredits
    {
        public string COURSE_CREDITS_KEY { get; set; }
        public int COURSE_CREDITS_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string COLLAGE_NAME { get; set; }
        public string ISCED_ID { get; set; }
        public string DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string DEP_DET_ID { get; set; }
        public decimal COMPULSORY_CREDITS { get; set; }
        public decimal ELECTIVE_CREDITS { get; set; }
    }
}
