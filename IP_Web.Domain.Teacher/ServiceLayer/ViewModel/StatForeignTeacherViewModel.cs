using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class StatForeignTeacherViewModel : IHasUniversityId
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
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "學系名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "教師總數總計")]
        public int D_5_COUNT { get; set; }
        [Display(Name = "教師總數男")]
        public int D_6_COUNT { get; set; }
        [Display(Name = "教師總數女")]
        public int D_7_COUNT { get; set; }
        [Display(Name = "教授男")]
        public int D_8_COUNT { get; set; }
        [Display(Name = "教授女")]
        public int D_9_COUNT { get; set; }
        [Display(Name = "副教授男")]
        public int D_10_COUNT { get; set; }
        [Display(Name = "副教授女")]
        public int D_11_COUNT { get; set; }

        [Display(Name = "助理教授男")]
        public int D_12_COUNT { get; set; }
        [Display(Name = "助理教授女")]
        public int D_13_COUNT { get; set; }
        [Display(Name = "講師男")]
        public int D_14_COUNT { get; set; }
        [Display(Name = "講師女")]
        public int D_15_COUNT { get; set; }
        [Display(Name = "其他教師男")]
        public int D_16_COUNT { get; set; }
        [Display(Name = "其他教師女")]
        public int D_17_COUNT { get; set; }
        //[Display(Name = "專任助理教授以上人數總計")]
        //public int D_18_COUNT { get; set; }
        //[Display(Name = "專任助理教授以上人數總計男")]
        //public int D_19_COUNT { get; set; }
        //[Display(Name = "專任助理教授以上人數總計女")]
        //public int D_20_COUNT { get; set; }
        //[Display(Name = "專任講師以上人數總計")]
        //public int D_21_COUNT { get; set; }
        //[Display(Name = "專任講師以上人數男")]
        //public int D_22_COUNT { get; set; }
        //[Display(Name = "專任講師以上人數女")]
        //public int D_23_COUNT { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
