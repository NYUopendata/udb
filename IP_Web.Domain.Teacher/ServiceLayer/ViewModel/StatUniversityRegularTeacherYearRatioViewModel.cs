using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class StatUniversityRegularTeacherYearRatioViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "當學年度")]
        public int CURRENT_TEACHER_COUNT { get; set; }    
        [Display(Name = "前一學年度")]
        public int NEARLY_1_TEACHER_COUNT { get; set; }
        [Display(Name = "前二學年度")]
        public int NEARLY_2_TEACHER_COUNT { get; set; }
        [Display(Name = "前三學年度")]
        public int NEARLY_3_TEACHER_COUNT { get; set; }

        [Display(Name = "前一學年度比率(%)")]
        public decimal CURRENT_GROWTH_RATE { get; set; }
        [Display(Name = "前二學年度比率(%)")]
        public decimal NEARLY_1_GROWTH_RATE { get; set; }
        [Display(Name = "前三學年度比率(%)")]
        public decimal NEARLY_2_GROWTH_RATE { get; set; }
        

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
