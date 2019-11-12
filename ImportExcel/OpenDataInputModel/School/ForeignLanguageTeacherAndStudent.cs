using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School
{
    public class ForeignLanguageTeacherAndStudent
    {
        public string DataSource { get; set; }

        public string Year { get; set; }

        public string PeriodKey { get; set; }

        public string Semester { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string IscedId { get; set; }

        public string IscedName { get; set; }

        public string EduSystemId { get; set; }

        public string EduSystemName { get; set; }

        public string TeachingLanguage { get; set; }

        public int NativeMale { get; set; }

        public int NativeFemale { get; set; }

        public int ForeignMale { get; set; }

        public int ForeignFemale { get; set; }

        public int FullTimeTeacher { get; set; }

        public int PartTimeTeacher { get; set; }
    }
}