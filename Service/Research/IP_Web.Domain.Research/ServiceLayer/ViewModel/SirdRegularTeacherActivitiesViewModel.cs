using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdRegularTeacherActivitiesViewModel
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
		
		[Display(Name = "學系代碼")]
		public string ISCED_ID { get; set; }

		[Display(Name = "系所名稱")]
		public string ISCED_NAME { get; set; }

		[Display(Name = "展演活動名稱")]
        public string D_5_COUNT { get; set; }
        
        [Display(Name = "展演主辦單位")]
        public string D_6_COUNT { get; set; }
		        
        [Display(Name = "展演活動辦理國家(地區)區域別")]
        public string D_7_COUNT { get; set; }

        [Display(Name = "開始日期")]
        public string D_8_COUNT { get; set; }

        [Display(Name = "結束日期")]
        public string D_9_COUNT { get; set; }          

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
