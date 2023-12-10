using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityOutsideTeacherAndRate_NewViewModel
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
		public string REGULAR_TEACHER { get; set; }

		[Display(Name = "小計")]
		public string TEACH_COUNT { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }


		[Display(Name = "教師類別")]
		public string TEACHER_TYPE { get; set; }

		[Display(Name = "教師類別")]
		public string TEACHER_COUNT { get; set; }

		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TEACH_PROF { get; set; }

		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TEACH_AP { get; set; }

		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TEACH_ASST_PROF { get; set; }

		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TEACH_INSTRUCTOR { get; set; }

		[Display(Name = "比率")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal TEACH_RATIO { get; set; }


		[Display(Name = "小計")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECH_COUNT { get; set; }

		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECH_PROF { get; set; }

		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECH_AP { get; set; }

		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECH_ASST_PROF { get; set; }

		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int TECH_INSTRUCTOR { get; set; }

		[Display(Name = "比率")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal TECH_RATIO { get; set; }


		[Display(Name = "小計")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int NON_REGULAR_COUNT { get; set; }

		[Display(Name = "教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int NON_REGULAR_PROF { get; set; }

		[Display(Name = "副教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int NON_REGULAR_AP { get; set; }

		[Display(Name = "助理教授")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int NON_REGULAR_ASST_PROF { get; set; }

		[Display(Name = "講師")]
		[DisplayFormat(DataFormatString = "{0:0,0}")]
		public int NON_REGULAR_INSTRUCTOR { get; set; }

		[Display(Name = "比率")]
		[DisplayFormat(DataFormatString = "{0:0,0.##}")]
		public decimal NON_REGULAR_RATIO { get; set; }

	}
}
