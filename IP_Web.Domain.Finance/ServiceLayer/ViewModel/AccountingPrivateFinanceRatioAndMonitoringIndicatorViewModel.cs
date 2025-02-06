using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel : IHasUniversityId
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
		[Display(Name = "學雜費收入變動率(%)")]
		public decimal TUITION_INCOME { get; set; }

		[Display(Name = "學雜費收入變動率(%)燈號")]
		public string TUITION_INCOME_LIGHT { get; set; }


		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "現金餘絀變動率(%)")]
        public decimal CASH_SURPLUS	{ get; set; }
				
		[Display(Name = "現金餘絀變動率(%)燈號")]
		public string CASH_SURPLUS_LIGHT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "本期餘絀比率(%)")]
        public decimal CURRENTT_SURPLUS	{ get; set; }

		[Display(Name = "本期餘絀比率(%)燈號")]
		public string CURRENTT_SURPLUS_LIGHT { get; set; }

		

		//[DisplayFormat(DataFormatString = "	{0}%")]
		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "現金流量比率(%)	")]
        public decimal CASH_FLOW { get; set; }

		[Display(Name = "現金流量比率(%)燈號")]
		public string CASH_FLOW_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "速動比率(%)")]
        public decimal QUICK_RATIO { get; set; }

		[Display(Name = "速動比率(%)燈號")]
		public string QUICK_RATIO_LIGHT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "可用資金比率(%)")]
		public decimal AVAILABLE_FUND { get; set; }

		[Display(Name = "可用資金比率(%)燈號")]
		public string AVAILABLE_FUND_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "負債權益比率(%)")]
        public decimal LIABILITIES { get; set; }

		[Display(Name = "負債權益比率(%)燈號")]
		public string LIABILITIES_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
		[DisplayFormat(DataFormatString = "{0:#,##0.###}")]
		[Display(Name = "舉債指數")]
        public decimal DEBT_INDEX { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
