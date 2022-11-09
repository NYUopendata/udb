using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityResearchBonusesAndTeacherSalariesViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校統計處代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }


        [Display(Name = "是否調整")]
        public string Adjustment { get; set; }
        [Display(Name = "支給數額調整情形")]
        public string Vocational { get; set; }
        [Display(Name = "經教師協議同意調整")]
        public string Agreement { get; set; }
        [Display(Name = "是否積欠專任教師薪資情形")]
        public string Back_pay { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }
}