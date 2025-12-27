using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateBalanceOfPaymentsViewModel: IHasUniversityId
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

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "各項收入")]
        public decimal INCOME { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "各項支出")]
        public decimal EXPENDITURE { get; set; }
				
		[DisplayFormat(DataFormatString = "{0:#,0}")]
		[Display(Name = "本期餘絀")]
        public decimal SURPLUS_OR_DEFICIT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "累積餘絀(108新增)")]
        public string ACCUMULATION_SURPLUS_OR_DEFICIT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

		//比例用
		//[DisplayFormat(DataFormatString = "	{0}%")]
		//[DisplayFormat(DataFormatString = "	{0}")]
	}
}
