using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.ViewModel
{
    public class InstitutionalEvaluationCycleTech1ViewModel : IHasUniversityId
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


        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }


        [Display(Name = "校務經營與發展")]
        public string POSITIONING { get; set; }

        [Display(Name = "課程與教學")]
        public string GOVERNANCE { get; set; }

        [Display(Name = "學生學習確保與成效")]
        public string TEACHING { get; set; }

        [Display(Name = "校務經營績效與自我改善")]
        public string PERFORMANCE { get; set; }

        [Display(Name = "持續改善與品質保證機制")]
        public string IMPROVEMENT { get; set; }

        [Display(Name = "備註")]
        public string ACTIVE { get; set; }
    }
}