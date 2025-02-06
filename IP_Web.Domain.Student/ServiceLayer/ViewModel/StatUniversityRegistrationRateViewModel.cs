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
    public class StatUniversityRegistrationRateViewModel : AbstractViewModel, IHasUniversityId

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
        /// <summary>
        /// 新生招生名額
        /// </summary>
        [Display(Name = "新生招生名額")]
        public int D_5_COUNT { get; set; }
        /// <summary>
        /// 新生保留入學資格人數
        /// </summary>
        [Display(Name = "新生保留入學資格人數")]
        public int D_6_COUNT { get; set; }
        /// <summary>
        /// 實際註冊人數
        /// </summary>
        [Display(Name = "實際註冊人數")]
        public int D_7_COUNT { get; set; }
        /// <summary>
        /// 新生註冊率
        /// </summary>
        [Display(Name = "新生註冊率(％)E =〔(C + D) / (A - B + D)〕*100％")]
        public decimal D_8_COUNT { get; set; }
        /// <summary>
        /// 全校招生特色說明
        /// </summary>
        [Display(Name = "全校招生特色說明")]
        public string D_9_COUNT { get; set; }

		/// <summary>
		/// 全校境外(新生)學生實際註冊人數（D）
		/// </summary>
		[Display(Name = "全校境外(新生)學生實際註冊人數(D)")]
		public string D_10_COUNT { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
