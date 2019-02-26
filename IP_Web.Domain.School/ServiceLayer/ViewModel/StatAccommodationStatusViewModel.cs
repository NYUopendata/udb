using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class StatAccommodationStatusViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "縣市別代碼")]
        public string COUNTY_ID { get; set; }


        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "縣市名稱")]
        public string COUNTY_NAME { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "一年級學生申請學校宿舍人數(A)")]
        public int D_5_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "自有宿舍住宿人數小計")]
        public int D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "自有宿舍住宿人數男")]
        public int D_7_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "自有宿舍住宿人數女")]
        public int D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學校租賃宿舍住宿人數小計")]
        public int D_9_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學校租賃宿舍住宿人數男")]
        public int D_10_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學校租賃宿舍住宿人數女")]
        public int D_11_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "一年級學生校外租屋人數(107學年度新增)小計")]
		public string D_13_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "一年級學生校外租屋人數(107學年度新增)男")]
		public string D_14_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "一年級學生校外租屋人數(107學年度新增)女")]
		public string D_15_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "學校提供一年級學生實際住宿之比率(%)E=(B+C)/（B+C+D）")]
        public decimal D_12_COUNT { get; set; }



        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

    }
}
