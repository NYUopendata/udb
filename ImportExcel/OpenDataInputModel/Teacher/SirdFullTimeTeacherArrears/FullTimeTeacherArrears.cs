using ImportExcel.OpenDataInputModel.Shared;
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

        public Period Period { get; set; }

        public UniversityInfo University { get; set; }

        public AcademicDepartment Department { get; set; }

        public string Name { get; set; }

        public YesOrNo HasBackPay { get; set; }

        public string Date { get; set; }

        public string Reason { get; set; }

        public static string NormalizeNullableField(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }
    }
}
