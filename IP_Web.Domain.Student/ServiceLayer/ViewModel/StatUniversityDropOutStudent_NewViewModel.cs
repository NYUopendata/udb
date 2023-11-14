using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatUniversityDropOutStudent_NewViewModel : AbstractViewModel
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
        /// 退學人數-小計
        /// </summary>
        [Display(Name = "小計")]
        public int D_8_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因學業成績
        /// </summary>
        [Display(Name = "因成績不佳或曠課時數過多")]
        public int D_9_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因操行成績
        /// </summary>
        [Display(Name = "因操行成績")]
        public int D_10_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因志趣不合
        /// </summary>
        [Display(Name = "因志趣不合")]
        public int D_11_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因逾期未註冊
        /// </summary>
        [Display(Name = "因逾期未註冊")]
        public int D_12_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因休學逾期未復學
        /// </summary>
        [Display(Name = "因休學逾期未復學")]
        public int D_13_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因懷孕
        /// </summary>
        [Display(Name = "因懷孕")]
        public int D_14_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因育嬰
        /// </summary>
        [Display(Name = "因育嬰")]
        public int D_15_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因病
        /// </summary>
        [Display(Name = "因傷病")]
        public int D_16_COUNT { get; set; }
        /// <summary>
        /// 退學人數-因工作需求
        /// </summary>
        [Display(Name = "因工作需求")]
        public int D_17_COUNT { get; set; }
        /// <summary>
        /// 退學人數-其他
        /// </summary>
        [Display(Name = "其他(不含死亡)")]
        public int D_18_COUNT { get; set; }

		/// <summary>
		/// 至學期底總退學人數-因經濟困難
		/// </summary>
		[Display(Name = "因經濟困難")]
		public string D_19_COUNT { get; set; }

		/// <summary>
		/// 至學期底總退學人數-因生涯規劃
		/// </summary>
		[Display(Name = "因生涯規劃")]
		public string D_20_COUNT { get; set; }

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
