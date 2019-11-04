using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class SirdStudentCounselingAndGuidanceImportModel
    {
        public SirdStudentCounselingAndGuidanceImportModel()
        {
            CounselingItems = new List<CounselingItem>();
        }

        public string Year { get; set; }
        public string Period { get; set; }

        public string Semester { get; set; }
        public string DataSource { get; set; }

        public string BuildType { get; set; }

        public string UniversityType { get; set; }

        public string UniversityId { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityName { get; set; }
        public List<CounselingItem> CounselingItems { get; set; }
    }

    public class CounselingItem
    {
        public string ItemName;
        public int Count;
    }
}