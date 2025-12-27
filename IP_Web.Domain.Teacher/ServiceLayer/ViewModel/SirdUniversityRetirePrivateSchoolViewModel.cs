using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityRetirePrivateSchoolViewModel : IHasUniversityId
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
        
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "小計")]
        public int Total { get; set; }

        [Display(Name = "再任專任教師人數")]
        public int Regular { get; set; }
        [Display(Name = "再任專任職員人數")]
        public int Vocational { get; set; }
        [Display(Name = "再任專任研究人員人數")]
        public int Research { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }

    }
}