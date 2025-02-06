using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPublicFinanceRatioViewModel : IHasUniversityId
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

		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		//[DisplayFormat(DataFormatString = "	{0}")]
		[Display(Name = "學雜費收入占總收入比率(%)")]
        public decimal TOTALINCOME_RATE { get; set; }

		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		//[DisplayFormat(DataFormatString = "	{0}")]
		[Display(Name = "負債占總資產比率(%)")]
        public decimal DEBTS_RATE { get; set; }

		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		//[DisplayFormat(DataFormatString = "	{0}")]
		[Display(Name = "速動比率(%)")]
        public decimal QUICK_RATE { get; set; }

		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		//[DisplayFormat(DataFormatString = "	{0}")]
		[Display(Name = "營運活動淨現金流量占流動負債比率(%)")]
        public decimal CASHFLOW_RATE { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
