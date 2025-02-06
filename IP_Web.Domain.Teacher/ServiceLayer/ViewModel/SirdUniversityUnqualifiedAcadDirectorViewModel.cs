using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityUnqualifiedAcadDirectorViewModel : IHasUniversityId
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

        [Display(Name = "身分類別")]
        public string D_5_COUNT { get; set; }
        [Display(Name = "學術主管不符合聘任資格且未改善之單位名稱")]
        public string D_6_COUNT { get; set; }

        [Display(Name = "備註")]
        public string COMMENT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
