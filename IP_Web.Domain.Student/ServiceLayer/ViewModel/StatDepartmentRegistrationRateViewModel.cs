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
    public class StatDepartmentRegistrationRateViewModel : AbstractViewModel, IHasUniversityId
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
        [Display(Name = "日間/進修代碼")]
        public string DNS_ID { get; set; }
        [Display(Name = "學制別代碼")]
        public string LEVEL_ID { get; set; }

        [Display(Name = "整合學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [Display(Name = "日間/進修")]
        public string DNS_NAME { get; set; }

        [Display(Name = "學制別名稱")]
        public string LEVEL_NAME { get; set; }
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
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

        [Display(Name = "各學系境外(新生)學生實際註冊人數(E)")]
        public string FOREIGN_REGISTER_COUNT { get; set; }

        [Display(Name = "新生註冊率")]
        public decimal D_8_COUNT { get; set; }

        [Display(Name = "系所招生特色說明")]
        public string D_9_COUNT { get; set; }

        [Display(Name = "招生特色說明資訊網")]
        public string D_10_COUNT { get; set; }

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
