using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdRegularResearchersViewModel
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
        [Display(Name = "單位代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "單位名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "國籍/地區別")]
        public string D_5_COUNT { get; set; }
        [Display(Name = "等級")]
        public string D_6_COUNT { get; set; }
        [Display(Name = "男")]
        public int D_7_COUNT { get; set; }
        [Display(Name = "女")]
        public int D_8_COUNT { get; set; }
        [Display(Name = "小計")]
        public int D_9_COUNT { get; set; }
        [Display(Name = "男")]
        public int D_10_COUNT { get; set; }
        [Display(Name = "女")]
        public int D_11_COUNT { get; set; }

        [Display(Name = "小計")]
        public int D_12_COUNT { get; set; }
        


		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
