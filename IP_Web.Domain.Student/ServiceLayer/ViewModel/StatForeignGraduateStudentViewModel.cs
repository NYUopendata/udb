using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatForeignGraduateStudentViewModel : AbstractViewModel, IHasUniversityId
    {
        /// <summary>
        /// 學年度
        /// </summary>
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
     
        /// <summary>
        /// 學校代碼
        /// </summary>
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        /// <summary>
        /// 公私立代碼
        /// </summary>
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        /// <summary>
        /// 體制代碼
        /// </summary>
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        /// <summary>
        /// 學系代碼
        /// </summary>
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }
        /// <summary>
        /// 學制代碼
        /// </summary>
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        /// <summary>
        /// 設立別
        /// </summary>
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        /// <summary>
        /// 學校類別
        /// </summary>
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        /// <summary>
        /// 學校名稱
        /// </summary>
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        /// <summary>
        /// 系所名稱
        /// </summary>
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        /// <summary>
        /// 學制班別
        /// </summary>
        [Display(Name = "學制班別(日間)")]
        public string HEIP_SYSTEM_NAME { get; set; }


		/// <summary>
		/// 境外畢業生總人數-小計
		/// </summary>
		[Display(Name = "小計")]
        public int D_5_COUNT { get; set; }
		/// <summary>
		/// 境外畢業生總人數-男
		/// </summary>
		[Display(Name = "男")]
        public int D_6_COUNT { get; set; }
		/// <summary>
		/// 境外畢業生總人數-女
		/// </summary>
		[Display(Name = "女")]
        public int D_7_COUNT { get; set; }


		/// <summary>
		/// 畢業外國學生-小計
		/// </summary>
		[Display(Name = "小計")]
		public string D_8_COUNT { get; set; }

		/// <畢業外國學生>
		/// 畢業僑生-男
		/// </summary>
		[Display(Name = "男")]
		public string D_9_COUNT { get; set; }

		/// <summary>
		/// 畢業外國學生-女
		/// </summary>
		[Display(Name = "女")]
		public string D_10_COUNT { get; set; }

		/// <summary>
		/// 畢業僑生學生-小計
		/// </summary>
		[Display(Name = "小計")]
		public string D_11_COUNT { get; set; }

		/// <summary>
		/// 畢業僑生學生-男
		/// </summary>
		[Display(Name = "男")]
		public string D_12_COUNT { get; set; }

		/// <summary>
		/// 畢業僑生學生-女
		/// </summary>
		[Display(Name = "女")]
		public string D_13_COUNT { get; set; }


		/// <summary>
		/// 畢業港澳地區學生-小計
		/// </summary>
		[Display(Name = "小計")]
		public string D_14_COUNT { get; set; }

		/// <summary>
		/// 畢業港澳地區學生-男
		/// </summary>
		[Display(Name = "男")]
		public string D_15_COUNT { get; set; }

		/// <summary>
		/// 畢業港澳地區學生-女
		/// </summary>
		[Display(Name = "女")]
		public string D_16_COUNT { get; set; }



		/// <summary>
		/// 畢業大陸地區學生-小計
		/// </summary>
		[Display(Name = "小計")]
		public string D_17_COUNT { get; set; }

		/// <summary>
		/// 畢業大陸地區學生-男
		/// </summary>
		[Display(Name = "男")]
		public string D_18_COUNT { get; set; }

		/// <summary>
		/// 畢業大陸地區學生-女
		/// </summary>
		[Display(Name = "女")]
		public string D_19_COUNT { get; set; }

        [Display(Name = "國家別代碼")]
        public string NATION_ID { get; set; }

        [Display(Name = "國家(地區)別")]
        public string NATION_CHT_NAME { get; set; }

        [Display(Name = "區域別代碼")]
        public string AREA_ID { get; set; }

        [Display(Name = "國家(地區)區域別")]
        public string AREA_CHT_NAME { get; set; }





        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
