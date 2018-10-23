using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData.ViewModel
{
    public class SirdUniversityOutsideTeacherAndRateViewModel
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

        [Display(Name = "專任教師數")]
        public int D_5_COUNT { get; set; }

		/// <summary>
		/// 編制外專任教師數-教師總數總計
		/// </summary>
		[Display(Name = "總計")]
        public int D_6_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 小計
		/// </summary>
		[Display(Name = "小計")]
        public int D_7_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 教授
		/// </summary>
		[Display(Name = "教授")]
		public int D_8_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		public int D_9_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		public int D_10_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 講師
		/// </summary>
		[Display(Name = "講師")]
		public int D_11_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專業技術人員 小計
		/// </summary>
		[Display(Name = "小計")]
		public int D_12_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專業技術人員 教授
		/// </summary>
		[Display(Name = "教授")]
		public int D_13_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專業技術人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		public int D_14_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專業技術人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		public int D_15_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專業技術人員 講師
		/// </summary>
		[Display(Name = "講師")]
		public int D_16_COUNT { get; set; }

		/// <summary> 
		/// 編制外專任教師數之比率
		/// </summary>
		[Display(Name = "編制外專任教師數之比率")]
		public decimal D_17_COUNT { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
