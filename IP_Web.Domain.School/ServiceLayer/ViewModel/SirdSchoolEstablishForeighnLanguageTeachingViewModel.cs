using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdSchoolEstablishForeighnLanguageTeachingViewModel : IHasUniversityId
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

		[Display(Name = "單位代碼")]
		public string ISCED_ID { get; set; }

		[Display(Name = "單位名稱")]
		public string ISCED_NAME { get; set; }

		[Display(Name = "學制代碼")]
		public string SYSTEM_ID { get; set; }

		[Display(Name = "學制班別")]
		public string SYSTEM_NAME { get; set; }
				
        [Display(Name = "授課語言")]
        public string TEACHING_LANGUAGE { get; set; }

        /// <summary>
        /// 修習全英（外）語院、系所、學位學程之學生人數本國學生數
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計")]
        public int DOMESTIC_STUDENT_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "男")]
		public int DOMESTIC_STUDENT_MALE_COUNT { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "女")]
		public int DOMESTIC_STUDENT_FEMALE_COUNT { get; set; }

        /// <summary>
        /// 修習全英（外）語院、系所、學位學程之學生人數境外學生數
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "小計")]
		public int FOREIGN_STUDENT_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "男")]
        public int FOREIGN_STUDENT_MALE_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "女")]
        public int FOREIGN_STUDENT_FEMALE_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
    }
}
