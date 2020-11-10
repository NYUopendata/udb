using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdInternationalAndCorssStraitSeminarViewModel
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
		        
        [Display(Name = "合作學校國別(地區)區域別")]
        public string AREA { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "與國外及兩岸大學建立姊妹校數")]
		public int D_5_COUNT { get; set; }

		//[DisplayFormat(DataFormatString = "{0:0,0}")]
		//[Display(Name = "與國外及兩岸大學建立姊妹校數")]
		//public decimal D_6_COUNT { get; set; }

		//[DisplayFormat(DataFormatString = "{0:0,0}")]
		//[Display(Name = "建立跨國學位合作(雙聯學制)學校數")]
		//public decimal D_7_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "件數")]
        public int D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "金額")]
        public decimal D_7_COUNT { get; set; }          

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
