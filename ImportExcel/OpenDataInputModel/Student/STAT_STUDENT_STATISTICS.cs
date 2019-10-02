using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 統計處大專校院學生人數
    /// </summary>
    public class STAT_STUDENT_STATISTICS : BaseInputModel
    {
        public STAT_STUDENT_STATISTICS()
        {
            DetialStudentList = new List<StatStudent>();
        }

        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string STAT_STUDENT_KEY;

        [Display(Name = "修改次數")]
        public int STAT_STUDENT_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "等級別")]
        public string LEVEL;

        [Display(Name = "日夜別")]
        public string DNS;

        [Display(Name = "班次")]
        public string CLASS;

        [Display(Name = "身份類別")]
        public string STATUS;

        [Display(Name = "年級")]
        public string GRADE;

        [Display(Name = "性別")]
        public string GENDER;

        [Display(Name = "縣市別代碼")]
        public string COUNTY_ID;

        [Display(Name = "人數")]
        public int COUNT;

        public List<StatStudent> DetialStudentList { get; set; }
    }

    public class StatStudent
    {
        [Display(Name = "身份類別")]
        public string STUDENT_STATUS;

        [Display(Name = "年級")]
        public string GRADE;

        [Display(Name = "性別")]
        public string GENDER;

        [Display(Name = "人數")]
        public int COUNT;

        [Display(Name = "就學辦法")]
        public string ADMISSION;
    }
}