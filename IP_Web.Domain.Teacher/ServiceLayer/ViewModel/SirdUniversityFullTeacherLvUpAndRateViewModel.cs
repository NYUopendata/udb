using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityFullTeacherLvUpAndRateViewModel : IHasUniversityId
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

        [Display(Name = "是否為教育部全部授權自審學校")]
        public string D_5_COUNT { get; set; }		
		
		public string PROMOTION_TYPE_ID { get; set; }


		[Display(Name = "專任教師升等方式")]
        public string D_6_COUNT { get; set; }
				
		[Display(Name = "專任教師申請升等之人數(A)")]
        public int D_7_COUNT { get; set; }

		/// <summary> 
		/// 專任教師通過升等之各職級人數-升等教授人數(B)
		/// </summary>
		[Display(Name = "升等教授人數(B)")]
		public int D_8_COUNT { get; set; }

		/// <summary> 
		/// 專任教師通過升等之各職級人數-專升等副教授人數(C)
		/// </summary>
		[Display(Name = "升等副教授人數(C)")]
		public int D_9_COUNT { get; set; }

		/// <summary> 
		/// 專任教師通過升等之各職級人數-升等助理教授人數(D)
		/// </summary>
		[Display(Name = "升等助理教授人數(D)")]
		public int D_10_COUNT { get; set; }

		/// <summary> 
		/// 專任教師通過升等之各職級人數-小計((E)=B+C+D)
		/// </summary>
		[Display(Name = "小計((E)=B+C+D)")]
		public int D_11_COUNT { get; set; }

	
		[Display(Name = "專任教師通過升等比率(%)(F)=(E/A)X100%")]
		[DisplayFormat(DataFormatString = "{0.##}", ApplyFormatInEditMode = true)]
		public decimal D_12_COUNT { get; set; }


		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
