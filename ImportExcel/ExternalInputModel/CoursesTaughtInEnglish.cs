using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class CoursesTaughtInEnglish
    {
        public string TAUGHT_IN_ENGLISH_KEY { get; set; }
        public int TAUGHT_IN_ENGLISH_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string DEPARTMENT_TYPE { get; set; }

        public string STATUS { get; set; }
        public string REGULAR { get; set; }
        public string GENDER { get; set; }
        public int COUNT { get; set; }
        public int ENGLISH_REGULAR_MALE { get; set; }
        public int ENGLISH_REGULAR_FEMALE { get; set; }
        public int ENGLISH_PARTTIME_MALE { get; set; }
        public int ENGLISH_PARTTIME_FEMALE { get; set; }
        public int NONENGLISH_REGULAR_MALE { get; set; }
        public int NONENGLISH_REGULAR_FEMALE { get; set; }
        public int NONENGLISH_PARTTIME_MALE { get; set; }
        public int NONENGLISH_PARTTIME_FEMALE { get; set; }
    }
}
