using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class StudbChineseDegreeDropOutStatus
    {
        public string DataSource;
        public int RPT_SEQ;
        public int Year;
        public string UniversityId;
        public string UniversityKEY;
        public string EduSystemId;
        public int TotalDropUpByYear;
        public int StudyInOrignalSchoolOnFirstSemisterOfNextYear;
        public int StudyInOtherSchoolOnFirstSemisterOnNextYear;
        public int NotStudyOnFirstSemisterOfNextYear;
    }
}