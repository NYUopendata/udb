using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class MoeTuitionsFeesWavierViewModel: IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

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

        //小計	低收入戶學生	中低收入戶學生	身心障礙學生及身心障礙人士子女	特殊境遇家庭之子女	原住民學生
        /// <summary>
        /// 學雜費減免人數-小計
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計")]
        public int D_5_COUNT { get; set; }

        /// <summary>
        /// 學雜費減免人數-低收入戶學生
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "低收入戶學生")]
        public int D_6_COUNT { get; set; }

        /// <summary>
        /// 學雜費減免人數-中低收入戶學生
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "中低收入戶學生")]
        public int D_7_COUNT { get; set; }

        /// <summary>
        /// 學雜費減免人數-身心障礙學生及身心障礙人士子女
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "身心障礙學生及身心障礙人士子女")]
        public int D_8_COUNT { get; set; }

        /// <summary>
        /// 學雜費減免人數-特殊境遇家庭之子女
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "特殊境遇家庭之子女")]
        public int D_9_COUNT { get; set; }

        /// <summary>
        /// 學雜費減免人數-原住民學生
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "原住民學生")]
        public int D_10_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}