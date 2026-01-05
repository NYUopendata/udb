using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateIncomeViewModel : IHasUniversityId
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

        //學雜費收入	推廣及產學收入	補助收入	受贈收入	利息收入	投資、基金及附屬機構收益	其他收入	合計
        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal TUITION { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal TUITION_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal INDUSTRY { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal INDUSTRY_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal GRANTS { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal GRANTS_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal RECEIVED { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal RECEIVED_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal INTEREST { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal INTEREST_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal INVEST { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal INVEST_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal OTHER { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal OTHER_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal TOTAL { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal TOTAL_PERCENT { get; set; }
        
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
