using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateCurrentExpenditureViewModel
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
        public decimal D_5_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_7_COUNT { get; set; }
        
        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_9_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_10_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_11_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_12_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_13_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_14_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_15_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_16_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_17_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_18_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_19_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_20_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_21_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_22_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "金額")]
        public decimal D_23_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "	{0}%")]
        [DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "%")]
        public decimal D_24_COUNT { get; set; }

        

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
