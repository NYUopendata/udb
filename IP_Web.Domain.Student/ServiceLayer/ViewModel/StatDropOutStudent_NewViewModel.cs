using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
	public class StatDropOutStudent_NewViewModel : AbstractViewModel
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
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "性別代碼")]
		public string GENDER_ID { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "性別")]
		public string GENDER_NAME { get; set; }




		[Display(Name = "在學學生數")]
		public int COUNT { get; set; }

		[Display(Name = "總計")]
		public int S_TOTAL { get; set; }
		/// <summary>
		/// 退學人數-小計
		/// </summary>
		[Display(Name = "小計")]
		public int STU_SUBTOTAL { get; set; }
		/// <summary>
		/// 退學人數-學業成績
		/// </summary>
		[Display(Name = "就讀學校、科系不符期待")]
		public int EXPECT { get; set; }
		/// <summary>
		/// 退學人數-操行成績低於標準
		/// </summary>
		[Display(Name = "懷孕")]
		public int PREGNANT { get; set; }
		/// <summary>
		/// 退學人數-志趣不合
		/// </summary>

		[Display(Name = "育嬰")]
		public int PARENTAL { get; set; }
		/// <summary>
		/// 退學人數-逾期未註冊
		/// </summary>
		[Display(Name = "傷病")]
		public int INJURIES { get; set; }
		/// <summary>
		/// 退學人數-休學逾期未復學
		/// </summary>
		[Display(Name = "經濟困難")]
		public string ECONOMY { get; set; }
		/// <summary>
		/// 退學人數-懷孕
		/// </summary>
		[Display(Name = "工作")]
		public int WORK { get; set; }
		/// <summary>
		/// 退學人數-育嬰
		/// </summary>
		[Display(Name = "其他(不含死亡)")]
		public int STU_OTHER { get; set; }
		/// <summary>
		/// 退學人數-病
		/// </summary>
		[Display(Name = "小計")]
		public int SCH_SUBTOTAL { get; set; }
		/// <summary>
		/// 退學人數-工作需求
		/// </summary>
		[Display(Name = "成績不佳或曠課時數過多")]
		public int STUDIES { get; set; }
		/// <summary>
		/// 至學期底總退學人數-其他
		/// </summary>
		[Display(Name = "操行成績低於標準")]
		public int CONDUCT { get; set; }

		/// <summary>
		/// 至學期底總退學人數-經濟困難
		/// </summary>
		[Display(Name = "因逾期未註冊")]
		public int OVERDUE { get; set; }

		/// <summary>
		/// 至學期底總退學人數-生涯規劃
		/// </summary>
		[Display(Name = "休學逾期未復學")]
		public int RESUMED { get; set; }

		[Display(Name = "其他(不含開除學籍及死亡)")]
		public int SCH_OTHER { get; set; }

		[Display(Name = "有效資料")]
		public string ACTIVE { get; set; }
		[Display(Name = "排序")]
		public int SORTING_CODE { get; set; }

		[Display(Name = "因志趣不合")]
		public int INCLINATION { get; set; }

		[Display(Name = "因生涯規劃")]
		public string CAREER { get; set; }

		public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
