using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class StatLibaryBookInforMationFundingViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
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
        [Display(Name = "購買圖書經費")]
        public decimal D_5_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學生數")]
        public decimal D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "每生平均圖書經費")]
        public decimal D_7_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "購買圖書經費")]
        public decimal D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學生數")]
        public decimal D_9_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "每生平均圖書經費")]
        public decimal D_10_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "購買圖書經費")]
        public decimal D_11_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學生數")]
        public decimal D_12_COUNT { get; set; }

        //工學類	其他學類	醫護學類	其他
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "每生平均圖書經費")]
        public decimal D_13_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0}")]
        [Display(Name = "近3年圖書經費之平均")]
        public decimal D_14_COUNT { get; set; }

     
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
