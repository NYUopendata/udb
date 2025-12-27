using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.ViewModel
{
    public class InstitutionalEvaluationCycle1ViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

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

        [Display(Name = "週期名稱")]
        public int CYCLE_START { get; set; }

        [Display(Name = "週期結束日")]
        public int CYCLE_END { get; set; }

        [Display(Name = "週期排序")]
        public int CYCLE_SEQ { get; set; }

        [Display(Name = "學校自我定位")]
        public string POSITIONING { get; set; }

        [Display(Name = "校務治理與經營")]
        public string GOVERNANCE { get; set; }

        [Display(Name = "教學與學習資源")]
        public string TEACHING { get; set; }

        [Display(Name = "績效與社會責任")]
        public string PERFORMANCE { get; set; }

        [Display(Name = "持續改善與品質保證機制")]
        public string IMPROVEMENT { get; set; }

        [Display(Name = "備註")]
        public string REMARK { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}