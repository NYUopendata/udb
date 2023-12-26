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
        public int COUNT { get; set; }

		/// <summary>
		/// 至學期底總休學人數-小計
		/// </summary>
		[Display(Name = "總計")]
        [ColumnSequence(12)]
        public int S_TOTAL { get; set; }

        /// <summary>
        /// 至學期底總休學人數-小計
        /// </summary>
        [Display(Name = "小計")]
        [ColumnSequence(13)]
        public int STU_SUBTOTAL { get; set; }

        /// <summary>
        /// 至學期底總休學人數-病
        /// </summary>
        [Display(Name = "傷病")]
        [ColumnSequence(14)]
        public int INJURIES { get; set; }
        /// <summary>
        /// 至學期底總休學人數-經濟困難
        /// </summary>
        [Display(Name = "經濟困難")]
        [ColumnSequence(15)]
        public int ECONOMY { get; set; }
        /// <summary>
        /// 至學期底總休學人數-學業成績
        /// </summary>
        [Display(Name = "就讀學校、科系不符期待")]
        [ColumnSequence(16)]
        public int EXPECT { get; set; }
        /// <summary>
        /// 至學期底總休學人數-志趣不合
        /// </summary>
        [Display(Name = "學業成績不佳")]
        [ColumnSequence(17)]
        public int STUDIES { get; set; }

        [Display(Name = "工作需求")]
        [ColumnSequence(18)]
        public int WORK { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-懷孕
        /// </summary>
        [Display(Name = "懷孕")]
        [ColumnSequence(19)]
        public int PREGNANT { get; set; }
        /// <summary>
        /// 學期內新辦理休學人數-育嬰
        /// </summary>
        [Display(Name = "育嬰")]
        [ColumnSequence(20)]
        public int PARENTAL { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-兵役
        /// </summary>
        [Display(Name = "兵役")]
        [ColumnSequence(21)]
        public int CONSCRIPT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-出國
        /// </summary>
        [Display(Name = "出國")]
        [ColumnSequence(22)]
        public int ABROAD { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-論文
        /// </summary>
        [Display(Name = "論文撰寫")]
        [ColumnSequence(23)]
        public int DISSERTATION { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-適應不良
        /// </summary>
        [Display(Name = "就學環境")]
        [ColumnSequence(24)]
        public int ENVIRONMENT { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-家人傷病
        /// </summary>
        [Display(Name = "家務或家人照顧")]
        [ColumnSequence(25)]
        public int FAMILY { get; set; }

        /// <summary>
        /// 學期內新辦理休學人數-考試訓練
        /// </summary>
        [Display(Name = "考試訓練")]
        [ColumnSequence(26)]
        public int EXAM { get; set; }


        /// <summary>
        /// 學生自請休學原因-其他
        /// </summary>
        [Display(Name = "其他")]
        [ColumnSequence(27)]
        public int STU_OTHER { get; set; }

        /// <summary>
        /// 學校勒令休學原因-小計
        /// </summary>
        [Display(Name = "小計")]
        [ColumnSequence(28)]
        public int SCH_SUBTOTAL { get; set; }

        /// <summary>
        /// 學校勒令休學原因-違反校規
        /// </summary>
        [Display(Name = "違反校規")]
        [ColumnSequence(29)]
        public int VIOLATE { get; set; }

        /// <summary>
        /// 學校勒令休學原因-其他
        /// </summary>
        [Display(Name = "其他")]
        [ColumnSequence(30)]
        public int SCH_OTHER { get; set; }

        [Display(Name = "其他")]
        [ColumnSequence(30)]
        public int OTHER { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;



        [Display(Name = "D_9_COUNT")]
        public int D_9_COUNT { get; set; }

        [Display(Name = "D_10_COUNT")]
        public int D_10_COUNT { get; set; }

        [Display(Name = "D_11_COUNT")]
        public int D_11_COUNT { get; set; }

        [Display(Name = "D_12_COUNT")]
        public int D_12_COUNT { get; set; }

        [Display(Name = "D_13_COUNT")]
        public int D_13_COUNT { get; set; }

        [Display(Name = "D_14_COUNT")]
        public int D_14_COUNT { get; set; }

        [Display(Name = "D_15_COUNT")]
        public int D_15_COUNT { get; set; }

        [Display(Name = "D_16_COUNT")]
        public int D_16_COUNT { get; set; }

        [Display(Name = "D_26_COUNT")]
        public int D_26_COUNT { get; set; }

        [Display(Name = "D_27_COUNT")]
        public int D_27_COUNT { get; set; }


        [Display(Name = "D_28_COUNT")]
        public int D_28_COUNT { get; set; }

        [Display(Name = "D_29_COUNT")]
        public int D_29_COUNT { get; set; }

        [Display(Name = "D_30_COUNT")]
        public int D_30_COUNT { get; set; }

        [Display(Name = "D_31_COUNT")]
        public int D_31_COUNT { get; set; }

        [Display(Name = "D_38_COUNT")]
        public int D_38_COUNT { get; set; }


        [Display(Name = "TOTAL")]
        public int TOTAL { get; set; }

        [Display(Name = "OVERDUE")]
        public int ADAPT { get; set; }


        [Display(Name = "INCLINATION")]
        public int INCLINATION { get; set; }

        [Display(Name = "OVERDUE")]
        public int OVERDUE { get; set; }
        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
