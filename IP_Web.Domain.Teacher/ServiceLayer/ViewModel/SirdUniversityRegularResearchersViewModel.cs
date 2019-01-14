using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityRegularResearchersViewModel
	{
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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

		[Display(Name = "國家(地區)區域別")]
		public string AREA { get; set; }

		/// <summary>
		/// 各等級 專任研究人員數
		/// </summary>
		[Display(Name = "研究員")]
        public int D_5_COUNT { get; set; }
        [Display(Name = "副研究員")]
        public int D_6_COUNT { get; set; }
        [Display(Name = "副研究員")]
        public int D_7_COUNT { get; set; }
        [Display(Name = "研究助理")]
        public int D_8_COUNT { get; set; }
        [Display(Name = "博士後研究人員數")]
        public int D_9_COUNT { get; set; }
     


		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
