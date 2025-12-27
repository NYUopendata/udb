using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdCoursesAndRatioViewModel : IHasUniversityId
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
				
        [Display(Name = "科目類別")]
        public string D_5_COUNT { get; set; }
		       
        [Display(Name = "必選修")]
        public string D_6_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "每學期課程開課數")]
		public int D_7_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "上課人數達100至199人")]
		public int D_8_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "上課人數達200人以上")]
		public int D_9_COUNT { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
