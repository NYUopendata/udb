using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class STAT_TEACHER_STATISTICS : BaseInputModel
    {
        public STAT_TEACHER_STATISTICS()
        {
            TeacherList = new List<DetialTeacher>();
        }

        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string STAT_TEACHER_KEY;

        [Display(Name = "修改次數")]
        public int STAT_TEACHER_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "日夜別")]
        public string DNS;

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "專兼位")]
        public string REGULAR;

        [Display(Name = "縣市別")]
        public string COUNTY_ID;

        public List<DetialTeacher> TeacherList;
    }

    public class DetialTeacher
    {
        [Display(Name = "編制內/外")]
        public string OFFICIAL_POST { get; set; }

        [Display(Name = "職級")]
        public string CONTRACT_RANK;

        [Display(Name = "性別")]
        public string GENDER;

        [Display(Name = "人數")]
        public int COUNT;
    }
}