using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdDerivativesViewModel: IHasUniversityId
    {
        [Display(Name = "年度")]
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




        [Display(Name = "衍生企業數")]
        public int Count { get; set; }
        [Display(Name = "衍生企業資本額組成之學校資源投入總金額(單位：元)")]
        public decimal Investment { get; set; }
        [Display(Name = "衍生企業回饋學校之總金額(單位：元)")]
        public decimal Feedback_Fund { get; set; }
        [Display(Name = "現職為專任教師並兼職公司職務者")]
        public int Part_Time { get; set; }
        [Display(Name = "現職專任教師借調至公司擔任職務者")]
        public int Secondment { get; set; }
        [Display(Name = "在學學生")]
        public int Undergraduate { get; set; }
        [Display(Name = "近5學年畢業之學生")]
        public int Graduate { get; set; }
        [Display(Name = "類別")]
        public int category { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }
}
