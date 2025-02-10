using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdDirectorAndSupervisorListViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public string YEAR { get; set; }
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
				
        [Display(Name = "學校財團法人名稱")]
        public string D_5_COUNT { get; set; }

        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "類別")]
        public string D_6_COUNT { get; set; }

		[Display(Name = "性別")]
		public string D_7_COUNT { get; set; }

		[Display(Name = "姓名")]
		public string D_8_COUNT { get; set; }

		[Display(Name = "屆數")]
		public string D_9_COUNT { get; set; }


		[Display(Name = "任期起迄年月日")]
		public string D_10_COUNT { get; set; }

		//[Display(Name = "任期起年月日")]
		//public string D_10_COUNT { get; set; }

		//[Display(Name = "任期迄年月日")]
		//public string D_11_COUNT { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
