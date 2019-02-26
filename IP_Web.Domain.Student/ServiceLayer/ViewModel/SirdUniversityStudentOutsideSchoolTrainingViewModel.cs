using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class SirdUniversityStudentOutsideSchoolTrainingViewModel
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
        /// <summary>
        /// 公私立代碼
        /// </summary>
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        /// <summary>
        /// 體制代碼
        /// </summary>
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }        
        /// <summary>
        /// 學制代碼
        /// </summary>
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        /// <summary>
        /// 設立別
        /// </summary>
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        /// <summary>
        /// 學校類別
        /// </summary>
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        /// <summary>
        /// 學校名稱
        /// </summary>
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        //[Display(Name = "系所代碼")]
        //public string ISCED_ID { get; set; }
        //[Display(Name = "系所名稱")]
        //public string ISCED_NAME { get; set; }
        /// <summary>
        /// 學制班別
        /// </summary>
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "實習屬性")]
        public string TRAINING_CREDIT { get; set; }
        [Display(Name = "實習場所國家(地區)區域別代碼")]
        public string AREA_ID { get; set; }
        [Display(Name = "實習場所國家(地區)區域別代碼")]
        public string AREA { get; set; }
        [Display(Name = "實習場所")]
        public string TRAINING_AREA { get; set; }
        [Display(Name = "實習時間")]
        public string TRAINING_PERIOD { get; set; }
        [Display(Name = "人數(次)")]
        public int D_6_COUNT { get; set; }
        [Display(Name = "總時數")]
        public float D_7_COUNT { get; set; }        
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
