using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class SirdStudentOutSideSchoolTraining
    {
        public SirdStudentOutSideSchoolTraining()
        {
            //TraingInfoList = new List<TraingInfo>();
        }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string IscedId { get; set; }
        public string DepartmentName { get; set; }
        public string SchoolSystem { get; set; }

        public string TrainingCredit { get; set; }
        public string Nation { get; set; }
        public string TrainingArea { get; set; }

        public string TrainingPeriod { get; set; }

        public decimal Hour { get; set; }
        public int Count { get; set; }
    }
}