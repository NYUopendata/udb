using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears
{
    public class FullTimeTeacherArrears
    {
        public string FullTeacherArrearsKey { get; set; }

        public int FullTeacherArrearsSerialKey { get; set; }

        public string DataSource { get; set; }

        public string PeriodKey { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string Name { get; set; }

        public string HasBackPay { get; set; }

        public string Date { get; set; }

        public string Reason { get; set; }
    }
}
