using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPublicFinancialStatusFollowUpViewModel : IHasUniversityId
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
        [Display(Name = "受查範圍(學年度)")]
        public string AUDIT_RANGE { get; set; }
 
        [Display(Name = "未發現重大異常情形")]
        public string NONE { get; set; }
               
        [Display(Name = "建議改進事項(件)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int IMPROVE { get; set; }

        [Display(Name = "更正事項(件)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int REVISE { get; set; }

        [Display(Name = "收回事項(件)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int RECOVER { get; set; }

        [Display(Name = "查明事項(件)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int INQUIRY { get; set; }

        [Display(Name = "其他事項(件)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OTHER { get; set; }

        [Display(Name = "本部持續追蹤改善結果說明")]
        public string RESULT { get; set; }

        [Display(Name = "備註")]
        public string COMMENT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
