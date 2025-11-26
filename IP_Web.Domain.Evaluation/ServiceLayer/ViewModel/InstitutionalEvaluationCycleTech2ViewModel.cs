using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.ViewModel
{
    public class InstitutionalEvaluationCycleTech2ViewModel : IHasUniversityId
    {
        [Display(Name = "年度")]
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

        [Display(Name = "校務治理與發展策略")]
        public string GOVERNANCE_STRATEGY { get; set; }

        [Display(Name = "教師教學品質之確保與支援")]
        public string TEACHING_QUALITY { get; set; }

        [Display(Name = "學生學習品質之確保與成效提升")]
        public string LEARNING_QUALITY { get; set; }

        [Display(Name = "自我改善與精進")]
        public string SELF_IMPROVEMENT { get; set; }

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