using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class StudbFllowUpOfDropOutStudentModel
    {
        public int Year;
        public string DataSource;
        public string UniversityId;
        public string UniversityName;
        public string UniversityKey;
        public string EdySystemId;
        public string Status;
        public int TotalSuspensionByYear;
        public int StudyInOriginalSchoolOnFirstSemesterOfNextYear;
        public int StudyInOtherSchoolOnFirstSemesterOfNextYear;
        public int NotStudyOnFirstSemesterOfNextYear;
        public int StudyInOrginalSameSystem;
        public int StudyInOrginalDiffSystem;
        public int StudyInOtherSameSystem;
        public int StudyInOtherDiffSystem;
    }
}