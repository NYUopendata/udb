using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityOutsideTeacherAndRateViewModel : IHasUniversityId
	{
		[Display(Name = "學年度")]
        public int YEAR { get; set; }
      
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        /// <summary>
        /// 學校識別碼
        /// </summary>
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

        [Display(Name = "專任教師數(不含其他教師)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public string TEACHER_COUNT { get; set; }

		/// <summary>
		/// 編制外專任教師數-教師總數總計
		/// </summary>
		[Display(Name = "總計")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OUT_TOTAL { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 教授
		/// </summary>
		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OUT_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OUT_AP { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OUT_ASST_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 講師
		/// </summary>
		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int OUT_INSTRUCTOR { get; set; }
				

		/// <summary> 
		/// 編制外專任教師數之比率
		/// </summary>
		[Display(Name = "編制外專任教師數之比率(%)")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public string OUT_RATIO { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
