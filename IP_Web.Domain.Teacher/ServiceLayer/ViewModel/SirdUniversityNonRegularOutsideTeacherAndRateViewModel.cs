using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityNonRegularOutsideTeacherAndRateViewModel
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
		public int REGULAR_TEACHER { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 教授
		/// </summary>
		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int PROJECT_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int PROJECT_AP { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int PROJECT_ASST_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 講師
		/// </summary>
		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int PROJECT_INSTRUCTOR { get; set; }

		/// <summary> 
		/// 編制外專任教師數之比率
		/// </summary>
		[Display(Name = "編制外專任教師數之比率(%)")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal PROJECT_RATIO { get; set; }


		/// <summary> 
		/// 編制外專任教師數-專案教學人員 教授
		/// </summary>
		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_STAFF_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_STAFF_AP { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_STAFF_ASST_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 講師
		/// </summary>
		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_STAFF_INSTRUCTOR { get; set; }

		/// <summary> 
		/// 編制外專任教師數之比率
		/// </summary>
		[Display(Name = "編制外專任教師數之比率(%)")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal TECHNICAL_STAFF_RATIO { get; set; }


		/// <summary> 
		/// 編制外專任教師數-專案教學人員 教授
		/// </summary>
		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_TEACHER_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 副教授
		/// </summary>
		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_TEACHER_AP { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 助理教授
		/// </summary>
		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_TEACHER_ASST_PROF { get; set; }

		/// <summary> 
		/// 編制外專任教師數-專案教學人員 講師
		/// </summary>
		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECHNICAL_TEACHER_INSTRUCTOR { get; set; }

		/// <summary> 
		/// 編制外專任教師數之比率
		/// </summary>
		[Display(Name = "編制外專任教師數之比率(%)")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal TECHNICAL_TEACHER_RATIO { get; set; }


		[Display(Name = "總數(E)")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TOTAL { get; set; }

		[Display(Name = "編制外專任教師比率(%)(F)")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal NON_REGULAR_TEACHER_RATIO { get; set; }



		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
