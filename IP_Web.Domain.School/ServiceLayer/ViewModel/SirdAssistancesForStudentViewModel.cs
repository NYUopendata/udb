using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdAssistancesForStudentViewModel:IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        //[Display(Name = "學期")]
        //public int SEMESTER { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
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

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "在學學生數小計")]
        public int TOTAL { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "在學學生數男")]
        public int MALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "在學學生數女")]
        public int FEMALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "獲弱勢學生助學計畫補助之受惠學生人數小計")]
        public int VULNERABLE_TOTAL { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "獲弱勢學生助學計畫補助之受惠學生人數男")]
        public int VULNERABLE_MALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "獲弱勢學生助學計畫補助之受惠學生人數女")]
        public int VULNERABLE_FEMALE { get; set; }

        [DisplayFormat(DataFormatString = "{0}")]
        [Display(Name = "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(%)")]
        public decimal VULNERABLE_FINANCIAL_AD_RATE { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
