using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateCurrentExpenditureViewModel : IHasUniversityId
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
        [Display(Name = "金額")]
        public decimal PERSONNEL { get; set; }

        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal PERSONNEL_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal AGENCY { get; set; }
        
        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal AGENCY_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal DEPRECIATION { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal DEPRECIATION_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal SCHOLARSHIP { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal SCHOLARSHIP_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal SUBSIDIZE { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal SUBSIDIZE_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal MAINTENANCE { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal MAINTENANCE_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal INTEREST_EXPENSE { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal INTEREST_EXPENSE_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal INVESTMENT_LOSS { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal INVESTMENT_LOSS_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal OTHER { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal OTHER_PERCENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal TOTAL { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "{0:#,##0.###}")]
        [Display(Name = "%")]
        public decimal TOTAL_PERCENT { get; set; }

        

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
