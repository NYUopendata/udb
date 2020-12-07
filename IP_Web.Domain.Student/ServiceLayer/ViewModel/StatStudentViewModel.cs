using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatStudentViewModel: AbstractViewModel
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
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "小計")]
        public int D_6_COUNT { get; set; }
        [Display(Name = "男")]
        public int D_7_COUNT { get; set; }
        [Display(Name = "女")]
        public int D_8_COUNT { get; set; }
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            yield return YEAR;
            yield return BUILD_TYPE_NAME;
            yield return UNIVERSITY_TYPE_NAME;
            yield return UNIVERSITY_ID;
            yield return UNIVERSITY_NAME;
            yield return ISCED_ID;
            yield return ISCED_NAME;
            yield return HEIP_SYSTEM_NAME;
            yield return D_6_COUNT;
            yield return D_7_COUNT;
            yield return D_8_COUNT;
        }
    }
}
