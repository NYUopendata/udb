using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class StatStudentRetentionRate
    {
        public StatStudentRetentionRate()
        {
            StudentRetentionInfoList = new List<StudentRetentionInfo>();
        }

        [Display(Name = "識別碼")]
        public string YEAR;

        [Display(Name = "識別碼")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string STUDENT_RETENTION_RATE_KEY;

        [Display(Name = "修改次數")]
        public int STUDENT_RETENTION_RATE_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學系統計處代碼")]
        public string DEPARTMENT_ID;

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<StudentRetentionInfo> StudentRetentionInfoList { get; set; }
    }

    public class StudentRetentionInfo
    {
        [Display(Name = "學制代碼")]
        public string SYSTEM_ID;

        [Display(Name = "日夜別")]
        public string DNS;

        [Display(Name = "等級別")]
        public string LEVEL;

        [Display(Name = "前一學年度1年級在學學生人數")]
        public int EX_FRESHMAN;

        [Display(Name = "當學年度2年級在學學生數")]
        public int CURRENT_SOPHOMORE;

        [Display(Name = "前一學年度學生就學穩定率")]
        public decimal EX_RETENTION_RATE;
    }
}