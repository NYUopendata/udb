using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdIndustryCooperativeResearchProjectCaseViewModel
	{
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        //[Display(Name = "學期")]
        //public int SEMESTER { get; set; }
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
        [Display(Name = "產學合作計畫")]
        public decimal D_5_COUNT { get; set; }
        
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "委訓計畫")]
        public decimal D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "產學合作計畫")]
        public decimal D_7_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "委訓計畫")]
        public decimal D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "產學合作計畫")]
        public decimal D_9_COUNT { get; set; }
          

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "委訓計畫")]
        public decimal D_10_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
