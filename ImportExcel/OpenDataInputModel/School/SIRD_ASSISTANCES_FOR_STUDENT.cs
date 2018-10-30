using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 大專校院弱勢學生助學計畫之其他助學措施人次統計表
    /// </summary>
    public class SIRD_ASSISTANCES_FOR_STUDENT: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string ASSISTANCES_KEY;
        [Display(Name = "修改次數")]
        public int ASSISTANCES_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "助學措施類別")]
        public string MEASURES_KIND;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "補助人數(次)")]
        public int COUNT;

        [Display(Name = "教育部補助金額")]
        public int MOE_DOLLAR;

        [Display(Name = "學校自籌金額")]
        public int SCHOOL_DOLLAR;

        [Display(Name = "補助人數(次)男")]
        public int MALE_COUNT;
        [Display(Name = "補助人數(次)女")]
        public int FEMALE_COUNT;
        [Display(Name = "教育部補助金額男")]
        public int MALE_MOE_DOLLAR;
        [Display(Name = "教育部補助金額女")]
        public int FEMALE_MOE_DOLLAR;
        [Display(Name = "學校自籌金額男")]
        public int MALE_SCHOOL_DOLLAR;
        [Display(Name = "學校自籌金額女")]
        public int FEMALE_SCHOOL_DOLLAR;
    }
}
