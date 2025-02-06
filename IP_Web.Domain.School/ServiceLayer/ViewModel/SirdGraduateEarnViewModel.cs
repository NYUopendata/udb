using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdGraduateEarnViewModel: IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }    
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

        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "學制班別(日間)")]
        public string HEIP_SYSTEM_NAME { get; set; }

        //畢業專業學分數	畢業通識/共同學分數	畢業實習學分數	畢業其他畢業學分數	畢業總學分數
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "畢業專業學分數")]
        public decimal PROFESSION { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "畢業通識/共同學分數")]
        public decimal COMMON { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "畢業實習學分數")]
        public decimal PRACTICE { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "畢業其他畢業學分數")]
        public decimal OTHER { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "畢業總學分數")]
        public decimal TOTAL { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
