using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel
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
		

		[Display(Name = "國家(地區)區域別")]
        public string AREA { get; set; }

		/// <summary>
		/// 境外學者來訪人次-國際學術研討會發表論文
		/// </summary>	
		[Display(Name = "境外學者來訪人次")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int D_3_COUNT { get; set; }

		[Display(Name = "專任教師參與人次")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int D_4_COUNT { get; set; }		

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
