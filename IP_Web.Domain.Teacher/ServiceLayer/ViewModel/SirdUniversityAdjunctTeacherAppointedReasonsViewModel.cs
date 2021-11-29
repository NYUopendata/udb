using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityAdjunctTeacherAppointedReasonsViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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

        [Display(Name = "兼任教師類別代碼")]
        public string TEACH_TYPE_ID { get; set; }
        [Display(Name = "兼任教師類別")]
        public string TEACH_TYPE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "前一學期兼任教師聘任人數(A)")]
        public int ADJUNCT_TEACHER { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "再聘(B)")]
        public int RENEW { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "新聘(C)")]
        public int NEW { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計 (D = B + C)")]
        public int TOTAL { get; set; }
        
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "不再續聘 (E = A - B)")]
        public int NOT_RENEW { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

    }
}
