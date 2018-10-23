using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class ForeignLanguageTeacherAndStudent
    {
        public string FOREIGN_LANGUAGE_KEY { get; set; }
        public int FOREIGN_LANGUAGE_SERIAL_KEY { get; set; }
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
        public string LANGUAGE_OF_TEACHING { get; set; }
        public string NATIVE_MALE { get; set; }
        public string NATIVE_FEMALE { get; set; }
        public string FOREIGN_MALE { get; set; }
        public string FOREIGN_FEMALE { get; set; }
        public string REGULAL_TEACHER { get; set; }
        public string PART_TIME_TEACHER { get; set; }
        public string SUPPORT_REGULAL_TEACHER { get; set; }
        //       FOREIGN_LANGUAGE_KEY Varchar(12) Not Null,
        //    Integer Not Null, 
        // Varchar(12) Not Null,
        //    Varchar(12) Not Null,
        //    Varchar(50) Not Null,
        //    Varchar(12) Not Null,
        //    Varchar(100) Not Null,
        //    Varchar(12) Not Null,
        //    Varchar(12) Not Null,
    }
}
