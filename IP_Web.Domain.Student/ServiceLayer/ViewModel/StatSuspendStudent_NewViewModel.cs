using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatSuspendStudent_NewViewModel: AbstractViewModel
    {
        [ColumnSequence(1)]
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [ColumnSequence(2)]
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
        [ColumnSequence(3)]
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [ColumnSequence(4)]
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }

        [ColumnSequence(5)]
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [ColumnSequence(6)]
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }

        [ColumnSequence(7)]
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "性別代碼")]
        public string GENDER_ID { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }


        [ColumnSequence(8)]
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [ColumnSequence(9)]
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [ColumnSequence(10)]
        [Display(Name = "性別")]
        public string GENDER_NAME { get; set; }

        [ColumnSequence(11)]
        [Display(Name = "在學學生數")]
        public int D_7_COUNT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-小計
        /// </summary>
        [Display(Name = "總計")]
        [ColumnSequence(12)]
        public int D_8_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因病
        /// </summary>
        [Display(Name = "因傷病")]
        [ColumnSequence(13)]
        public int D_9_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因經濟困難
        /// </summary>
        [Display(Name = "因經濟困難")]
        [ColumnSequence(14)]
        public int D_10_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因學業成績
        /// </summary>
        [Display(Name = "因學業成績")]
        [ColumnSequence(15)]
        public int D_11_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因志趣不合
        /// </summary>
        [Display(Name = "因志趣不合")]
        [ColumnSequence(16)]
        public int D_12_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因工作需求
        /// </summary>
        [Display(Name = "因工作需求")]
        [ColumnSequence(17)]
        public int D_13_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因懷孕
        /// </summary>
        [Display(Name = "因懷孕")]
        [ColumnSequence(18)]
        public int D_14_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因育嬰
        /// </summary>
        [Display(Name = "因育嬰")]
        [ColumnSequence(19)]
        public int D_15_COUNT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-其他
        /// </summary>
        [Display(Name = "其他")]
        [ColumnSequence(26)]
        public int D_16_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因兵役
		/// </summary>
		[Display(Name = "因兵役")]
        [ColumnSequence(20)]
        public string D_26_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因出國
		/// </summary>
		[Display(Name = "因出國")]
        [ColumnSequence(21)]
        public string D_27_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因論文
		/// </summary>
		[Display(Name = "因論文")]
        [ColumnSequence(22)]
        public string D_28_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因適應不良
		/// </summary>
		[Display(Name = "因適應不良")]
        [ColumnSequence(23)]
        public string D_29_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因家人傷病
		/// </summary>
		[Display(Name = "因家人傷病")]
        [ColumnSequence(24)]
        public string D_30_COUNT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因考試訓練")]
        [ColumnSequence(25)]
        public string D_31_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-小計
		/// </summary>
		[Display(Name = "總計")]
        [ColumnSequence(27)]
        public int D_17_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因病
        /// </summary>
        [Display(Name = "因傷病")]
        [ColumnSequence(28)]
        public int D_18_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因經濟困難
        /// </summary>
        [Display(Name = "因經濟困難")]
        [ColumnSequence(29)]
        public int D_19_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因學業成績
        /// </summary>
        [Display(Name = "因學業成績不佳")]
        [ColumnSequence(30)]
        public int D_20_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因志趣不合
        /// </summary>
        [Display(Name = "因志趣不合")]
        [ColumnSequence(31)]
        public int D_21_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因工作需求
        /// </summary>
        [Display(Name = "因工作需求")]
        [ColumnSequence(32)]
        public int D_22_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因懷孕
        /// </summary>
        [Display(Name = "因懷孕")]
        [ColumnSequence(33)]
        public int D_23_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-因育嬰
        /// </summary>
        [Display(Name = "因育嬰")]
        [ColumnSequence(34)]
        public int D_24_COUNT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-其他
        /// </summary>
        [Display(Name = "其他")]
        [ColumnSequence(41)]
        public int D_25_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因兵役
		/// </summary>
		[Display(Name = "因兵役")]
        [ColumnSequence(35)]
        public string D_32_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因出國
		/// </summary>
		[Display(Name = "因出國")]
        [ColumnSequence(36)]
        public string D_33_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因論文
		/// </summary>
		[Display(Name = "因論文撰寫")]
        [ColumnSequence(37)]
        public string D_34_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因適應不良
		/// </summary>
		[Display(Name = "因適應不良")]
        [ColumnSequence(38)]
        public string D_35_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因家人傷病
		/// </summary>
		[Display(Name = "因家人傷病")]
        [ColumnSequence(39)]
        public string D_36_COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因考試訓練")]
        [ColumnSequence(40)]
        public string D_37_COUNT { get; set; }

        /// <summary>
		/// 至學期底總休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因逾期未註冊、繳費、選課")]
        public string D_38_COUNT { get; set; }

        /// <summary>
		/// 至學期底總休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因逾期未註冊、繳費、選課")]
        public string D_39_COUNT { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            yield return YEAR;
            yield return SEMESTER;
            yield return BUILD_TYPE_NAME;
            yield return UNIVERSITY_TYPE_NAME;
            yield return UNIVERSITY_ID;
            yield return UNIVERSITY_NAME;
            yield return ISCED_ID;
            yield return ISCED_NAME;
            yield return HEIP_SYSTEM_NAME;
            yield return GENDER_NAME;
            yield return D_7_COUNT;
            yield return D_8_COUNT;
            yield return D_9_COUNT;
            yield return D_10_COUNT;
            yield return D_11_COUNT;
            yield return D_12_COUNT;
            yield return D_13_COUNT;
            yield return D_14_COUNT;
            yield return D_15_COUNT;
            yield return D_26_COUNT;
            yield return D_27_COUNT;
            yield return D_28_COUNT;
            yield return D_29_COUNT;
            yield return D_30_COUNT;
            yield return D_31_COUNT;
            yield return D_16_COUNT;
            yield return D_17_COUNT;
            yield return D_18_COUNT;
            yield return D_19_COUNT;
            yield return D_20_COUNT;
            yield return D_21_COUNT;
            yield return D_22_COUNT;
            yield return D_23_COUNT;
            yield return D_24_COUNT;
            yield return D_32_COUNT;
            yield return D_33_COUNT;
            yield return D_34_COUNT;
            yield return D_35_COUNT;
            yield return D_36_COUNT;
            yield return D_37_COUNT;
            yield return D_25_COUNT;
        }
    }
}
