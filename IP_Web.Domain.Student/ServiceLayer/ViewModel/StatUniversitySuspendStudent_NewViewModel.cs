using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatUniversitySuspendStudent_NewViewModel:AbstractViewModel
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
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "性別")]
        public string GENDER_NAME { get; set; }

        /// <summary>
        /// 在學學生數
        /// </summary>
        [Display(Name = "在學學生數")]
        public int D_7_COUNT { get; set; }


        /// <summary>
        /// 學期內新辦理休學人數-小計
        /// </summary>
        [Display(Name = "小計")]
        public int D_8_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-傷病
        /// </summary>
        [Display(Name = "傷病")]
        public int D_9_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-經濟困難
        /// </summary>
        [Display(Name = "經濟困難")]
        public int D_10_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-學業成績
        /// </summary>
        [Display(Name = "學業成績不佳")]
        public int D_11_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-志趣不合
        /// </summary>
        [Display(Name = "就讀學校、科系不符期待")]
        public int D_12_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-工作需求
        /// </summary>
        [Display(Name = "工作")]
        public int D_13_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-懷孕
        /// </summary>
        [Display(Name = "懷孕")]
        public int D_14_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-育嬰
        /// </summary>
        [Display(Name = "育嬰")]
        public int D_15_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-其他
        /// </summary>
        [Display(Name = "其他")]
        public int D_16_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-兵役
		/// </summary>
		[Display(Name = "兵役")]
		public string D_26_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-出國
		/// </summary>
		[Display(Name = "出國")]
		public string D_27_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-論文
		/// </summary>
		[Display(Name = "論文撰寫")]
		public string D_28_COUNT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-就學環境
        /// </summary>
        [Display(Name = "就學環境")]
		public string D_29_COUNT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-家務或家人照顧
        /// </summary>
        [Display(Name = "家務或家人照顧")]
		public string D_30_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-考試訓練
		/// </summary>
		[Display(Name = "考試訓練")]
		public string D_31_COUNT { get; set; }


		/// <summary>
		/// 至學期底總休學人數-小計
		/// </summary>
		[Display(Name = "總計")]
        public int D_17_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-傷病
        /// </summary>
        [Display(Name = "傷病")]
        public int D_18_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-經濟困難
        /// </summary>
        [Display(Name = "經濟困難")]
        public int D_19_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-學業成績
        /// </summary>
        [Display(Name = "學業成績不佳")]
        public int D_20_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-志趣不合
        /// </summary>
        [Display(Name = "志趣不合")]
        public int D_21_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-工作需求
        /// </summary>
        [Display(Name = "工作")]
        public int D_22_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-懷孕
        /// </summary>
        [Display(Name = "懷孕")]
        public int D_23_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-育嬰
        /// </summary>
        [Display(Name = "育嬰")]
        public int D_24_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-其他
        /// </summary>
        [Display(Name = "其他")]
        public int D_25_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-兵役
		/// </summary>
		[Display(Name = "兵役")]
		public string D_32_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-出國
		/// </summary>
		[Display(Name = "出國")]
		public string D_33_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-論文
		/// </summary>
		[Display(Name = "論文撰寫")]
		public string D_34_COUNT { get; set; }

        /// <summary>
        /// 至學期底總休學人數-就學環境
        /// </summary>
        [Display(Name = "就學環境")]
		public string D_35_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-家人傷病
		/// </summary>
		[Display(Name = "家務或家人照顧")]
		public string D_36_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-考試訓練
		/// </summary>
		[Display(Name = "考試訓練")]
		public string D_37_COUNT { get; set; }

        /// <summary>
		/// 學期內新辦理休學人數-逾期未註冊、繳費、選課
		/// </summary>
        [Display(Name = "逾期未註冊、繳費、選課")]
        public string D_38_COUNT { get; set; }

        /// <summary>
		/// 至學期底總休學人數-逾期未註冊、繳費、選課
		/// </summary>
        [Display(Name = "逾期未註冊、繳費、選課")]
        public string D_39_COUNT { get; set; }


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
