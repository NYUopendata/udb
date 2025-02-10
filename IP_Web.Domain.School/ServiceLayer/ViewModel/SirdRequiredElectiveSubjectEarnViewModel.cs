using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdRequiredElectiveSubjectEarnViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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
        public string SYSTEM_ID { get; set; }
        [Display(Name = "學制班別(日間)")]
        public string SYSTEM_NAME { get; set; }

        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        [DisplayFormat(DataFormatString = "	{0:0.##}")]
        [Display(Name = "專業必修實際開設學分數")]
        public decimal COMPULSORY_CREDITS { get; set; }
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        [DisplayFormat(DataFormatString = "	{0:0.##}")]
        [Display(Name = "專業選修實際開設學分數")]
        public decimal ELECTIVE_CREDITS { get; set; }       

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
