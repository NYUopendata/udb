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
    public class StatSuspendStudentViewModel: AbstractViewModel, IHasUniversityId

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
        public int COUNT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-小計
        /// </summary>
        [Display(Name = "總計")]
        [ColumnSequence(12)]
        public int TOTAL { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因病
        /// </summary>
        [Display(Name = "因傷病")]
        [ColumnSequence(13)]
        public int INJURIES { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因經濟困難
        /// </summary>
        [Display(Name = "因經濟困難")]
        [ColumnSequence(14)]
        public int ECONOMY { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因學業成績
        /// </summary>
        [Display(Name = "因學業成績不佳")]
        [ColumnSequence(15)]
        public int STUDIES { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因志趣不合
        /// </summary>
        [Display(Name = "因志趣不合")]
        [ColumnSequence(16)]
        public int INCLINATION { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因工作需求
        /// </summary>
        [Display(Name = "因工作需求")]
        [ColumnSequence(17)]
        public int WORK { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因懷孕
        /// </summary>
        [Display(Name = "因懷孕")]
        [ColumnSequence(18)]
        public int PREGNANT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-因育嬰
        /// </summary>
        [Display(Name = "因育嬰")]
        [ColumnSequence(19)]
        public int PARENTAL { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-其他
        /// </summary>
        [Display(Name = "其他")]
        [ColumnSequence(26)]
        public int OTHER { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因兵役
		/// </summary>
		[Display(Name = "因兵役")]
        [ColumnSequence(20)]
        public string CONSCRIPT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因出國
		/// </summary>
		[Display(Name = "因出國")]
        [ColumnSequence(21)]
        public string ABROAD { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因論文
		/// </summary>
		[Display(Name = "因論文撰寫")]
        [ColumnSequence(22)]
        public string DISSERTATION { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因適應不良
		/// </summary>
		[Display(Name = "因適應不良")]
        [ColumnSequence(23)]
        public string ADAPT { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因家人傷病
		/// </summary>
		[Display(Name = "因家人傷病")]
        [ColumnSequence(24)]
        public string FAMILY { get; set; }

		/// <summary>
		/// 學期內新辦理休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因考試訓練")]
        [ColumnSequence(25)]
        public string EXAM { get; set; }


        /// <summary>
		/// 至學期底總休學人數-因考試訓練
		/// </summary>
		[Display(Name = "因逾期未註冊、繳費、選課")]
        public string OVERDUE { get; set; }

 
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
            yield return COUNT;
            yield return TOTAL;
            yield return INJURIES;
            yield return ECONOMY;
            yield return STUDIES;
            yield return INCLINATION;
            yield return WORK;
            yield return PREGNANT;
            yield return PARENTAL;
            yield return CONSCRIPT;
            yield return ABROAD;
            yield return DISSERTATION;
            yield return ADAPT;
            yield return FAMILY;
            yield return EXAM;
            yield return OVERDUE;
            yield return OTHER;
        }
    }
}
