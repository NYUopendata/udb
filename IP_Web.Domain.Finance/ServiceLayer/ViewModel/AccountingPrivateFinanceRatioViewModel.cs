using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateFinanceRatioViewModel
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

		//[DisplayFormat(DataFormatString = "	{0}%")]
		//[DisplayFormat(DataFormatString = "	{0}")]
		//[Display(Name = "項目")]
		//public decimal D_5_COUNT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "累積餘絀比率(%)")]
        public decimal D_5_COUNT { get; set; }
				
		[Display(Name = "累積餘絀比率(%)燈號")]
		public string D_5_COUNT_LIGHT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "資產效益比率(%)")]
        public decimal D_6_COUNT { get; set; }

		[Display(Name = "資產效益比率(%)燈號")]
		public string D_6_COUNT_LIGHT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "學雜費收入變動率(%)")]
        public decimal D_7_COUNT { get; set; }

		[Display(Name = "學雜費收入變動率(%)燈號")]
		public string D_7_COUNT_LIGHT { get; set; }

		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "現金流量比率(%)	")]
        public decimal D_8_COUNT { get; set; }

		[Display(Name = "現金流量比率(%)燈號")]
		public string D_8_COUNT_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "速動比率(%)")]
        public decimal D_9_COUNT { get; set; }

		[Display(Name = "速動比率(%)燈號")]
		public string D_9_COUNT_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "負債變動率(%)")]
        public decimal D_10_COUNT { get; set; }

		[Display(Name = "負債變動率(%)燈號")]
		public string D_10_COUNT_LIGHT { get; set; }


		//[DisplayFormat(DataFormatString = "	{0}%")]
        //[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "舉債指數(%)")]
        public decimal D_11_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
