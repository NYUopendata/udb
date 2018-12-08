using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 大專校院各學系(所、學位學程)新生註冊率
    /// </summary>
    public class STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS : BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string DEPARTMENT_REGISTRATION_KEY;

        [Display(Name = "修改次數")]
        public int DEPARTMENT_REGISTRATION_SERIAL_KEY;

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

        [Display(Name = "特色說明")]
        public string FEATURES;

        [Display(Name = "特色說明資訊網")]
        public string WEB_SITE;

        [Display(Name = "新生招生名額")]
        public int NEW_STUDENT_ALLOWED_COUNT;

        [Display(Name = "新生保留入學資格人數")]
        public int KEEP_QUALIFICATION_COUNT;

        [Display(Name = "實際註冊人數")]
        public int REGISTER_COUNT;

        [Display(Name = "境外新生實際註冊人數")]
        public int FOREIGN_REGISTER_COUNT;

        [Display(Name = "新生註冊率")]
        public decimal REGISTER_PERCENT;
    }
}