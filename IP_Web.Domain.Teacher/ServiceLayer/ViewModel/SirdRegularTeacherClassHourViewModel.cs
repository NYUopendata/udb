using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdRegularTeacherClassHourViewModel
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

        [Display(Name = "專任教師平均每週授課時數教授")]
        public decimal D_5_COUNT { get; set; }
        [Display(Name = "專任教師平均每週授課時數副教授")]
        public decimal D_6_COUNT { get; set; }
        [Display(Name = "專任教師平均每週授課時數助理教授")]
        public decimal D_7_COUNT { get; set; }
        [Display(Name = "專任教師平均每週授課時數講師")]
        public decimal D_8_COUNT { get; set; }
        [Display(Name = "專任教師平均每週授課時數其他教師")]
        public decimal D_9_COUNT { get; set; }
        //[Display(Name = "專任教師平均每週授課時數小計")]
        //public decimal D_10_COUNT { get; set; }
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
