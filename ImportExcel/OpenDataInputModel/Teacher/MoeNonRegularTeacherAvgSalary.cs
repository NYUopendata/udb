using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class MoeNonRegularTeacherAvgSalary
    {
        public MoeNonRegularTeacherAvgSalary()
        {
            AvgSalaryInfoList = new List<AvgSalaryInfo>();
        }

        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string NON_REGULARAVG_SALARY_KEY;

        [Display(Name = "修改次數")]
        public int NON_REGULAR_AVG_SALARY_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "編制內/外")]
        public string OFFICIAL_POST;

        [Display(Name = "教師分類")]
        public string TEACHER_KIND { get; set; }

        public List<AvgSalaryInfo> AvgSalaryInfoList { get; set; }
    }

    public class AvgSalaryInfo
    {
        public string CONTRACT_RANK { get; set; }

        public string AVG_SALARY { get; set; }

        public string AVG_RATIO { get; set; }
    }
}