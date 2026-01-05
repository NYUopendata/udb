using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class StatStudentDormitoryViewModel: IHasUniversityId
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

        [Display(Name = "縣市別代碼")]
        public string CITY_ID { get; set; }

        [Display(Name = "縣市別")]
        public string CITY { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "申請學校宿舍人數(A)")]
        public int NUMBER_OF_APPLICANTS { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計(B)")]
        public int OWNERS_RESIDENCE_TOTAL { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "男")]
        public int OWNERS_RESIDENCE_MALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "女")]
        public int OWNERS_RESIDENCE_FEMALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計(C)")]
        public int RENT_RESIDENCE_TOTAL { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "男")]
        public int RENT_RESIDENCE_MALE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "女")]
        public int RENT_RESIDENCE_FEMALE { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "小計(D)")]
		public string OUTSIDE_RENT_RESIDENCE_TOTAL { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "男")]
		public string OUTSIDE_RENT_RESIDENCE_MALE { get; set; }

		[DisplayFormat(DataFormatString = "{0:0,0}")]
		[Display(Name = "女")]
		public string OUTSIDE_RENT_RESIDENCE_FEMALE { get; set; }

		[DisplayFormat(DataFormatString = "	{0}")]
        [Display(Name = "學校提供學生實際住宿之比率(%)E=(B+C)/（B+C+D）")]
        public decimal RESIDENCE_PERCENT { get; set; }        

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
