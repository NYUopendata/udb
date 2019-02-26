using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateCapitalExpendituresViewModel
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
        [Display(Name = "機械儀器及設備")]
        public decimal D_5_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "圖書及博物")]
        public decimal D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "無形資產")]
        public decimal D_7_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "土地及土地改良物")]
        public decimal D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "房屋及建築")]
        public decimal D_9_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "其他動產及不動產")]
        public decimal D_10_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "合計")]
        public decimal D_11_COUNT { get; set; }
        
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
