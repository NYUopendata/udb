using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdRegularAdjunctTeacherRatioViewModel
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

		[Display(Name = "學制代碼")]
		public string HEIP_SYSTEM_ID { get; set; }

		[Display(Name = "學制班別(日間)")]
		public string HEIP_SYSTEM_NAME { get; set; }
				

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "專任教師授課數	-必修")]
		public int Full_Teacher_Required { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "專任教師授課數	-選修")]
		public int Full_Teacher_Elective { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "兼任教師授課數	-必修")]
		public int Part_Teacher_Required { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "兼任教師授課數	-選修")]
        public int Part_Teacher_Elective { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0.0#}")]
        [Display(Name = "由專任教師授課比率(%)")]
        public decimal Full_Ratio { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0.0#}")]
        [Display(Name = "由兼任教師授課比率(%)")]
        public decimal Part_Ratio { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
