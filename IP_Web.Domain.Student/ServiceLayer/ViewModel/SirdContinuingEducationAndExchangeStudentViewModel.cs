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
    public class SirdContinuingEducationAndExchangeStudentViewModel : AbstractViewModel, IHasUniversityId
    {
        /// <summary>
        /// 學年度
        /// </summary>
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        /// <summary>
        /// 學期
        /// </summary>
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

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
        /// 國別代碼
        /// </summary>
        [Display(Name = "區域代碼")]
        public string AREA_ID { get; set; }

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
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }

        [Display(Name = "國家別代碼")]
        public string NATION_ID { get; set; }

        [Display(Name = "國家(地區)別")]
        public string NATION_CHT_NAME { get; set; }

        /// <summary>
        /// 國別名稱
        /// </summary>
        [Display(Name = "國別名稱")]
        public string AREA_NAME { get; set; }

        /// <summary>
        /// 在學學生數
        /// </summary>
        [Display(Name = "在學學生數(日間)")]
        public string D_6_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-至少1學期(修讀學分)以上人數-小計
        /// </summary>
        [Display(Name = "小計")]
        public int D_7_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-至少1學期(修讀學分)以上人數-男
        /// </summary>
        [Display(Name = "男")]
        public int D_8_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-至少1學期(修讀學分)以上人數-女
        /// </summary>
        [Display(Name = "女")]
        public int D_9_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-未滿1學期(修讀學分)以下人數-小計
        /// </summary>
        [Display(Name = "小計")]
        public int D_10_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-未滿1學期(修讀學分)以下人數-男
        /// </summary>
        [Display(Name = "男")]
        public int D_11_COUNT { get; set; }

        /// <summary>
        /// 本國學生出國進修交流-未滿1學期(修讀學分)以下人數-女
        /// </summary>
        [Display(Name = "女")]
        public int D_12_COUNT { get; set; }

        /// <summary>
        /// 有效資料
        /// </summary>
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}