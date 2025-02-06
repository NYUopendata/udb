using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateTuitionsFeesIncomeViewModel:IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "計算年度")]
        public string YEAR_TYPE { get; set; }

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

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學雜費收入(單位：千元)")]
        public decimal TUITION_INCOME { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "業務總收入(總收入)(單位：千元)")]
        public decimal TOTAL_INCOME { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "學雜費收入占總收入之比率(%)")]
        public decimal INCOME_PERCENT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}