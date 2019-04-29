using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdFullTeacherAndForeignExpertAcadExchangeViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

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

        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "國家(地區)區域別")]
        public string AREA { get; set; }

        /// <summary>
        /// 境外學者來訪人次-國際學術研討會發表論文
        /// </summary>
        [Display(Name = "境外學者來訪人次")]
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        public int FOREIGN_VISIT { get; set; }

        [Display(Name = "專任教師參與人次")]
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        public int TEACHER_PARTICIPATE { get; set; }

        ///// <summary>
        ///// 境外學者來訪人次-國際學術研討會發表論文
        ///// </summary>
        //[Display(Name = "國際學術研討會發表論文")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_5_COUNT { get; set; }

        ///// <summary>
        ///// 境外學者來訪人次-國際學術合作
        ///// </summary>
        //[Display(Name = "國際學術合作")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_6_COUNT { get; set; }

        ///// <summary>
        ///// 境外學者來訪人次-演講
        ///// </summary>
        //[Display(Name = "演講")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_7_COUNT { get; set; }

        ///// <summary>
        ///// 境外學者來訪人次-研習活動
        ///// </summary>
        //[Display(Name = "研習活動")]
        //[DisplayFormat(DataFormatString ="{0:0,0}")]
        //public int D_8_COUNT { get; set; }

        ///// <summary>
        ///// 境外學者來訪人次-講學
        ///// </summary>
        //[Display(Name = "講學")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_9_COUNT { get; set; }

        ///// <summary>
        ///// 專任教師參與人次-國際學術研討會發表論文
        ///// </summary>
        //[Display(Name = "國際學術研討會發表論文")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_10_COUNT { get; set; }

        ///// <summary>
        ///// 專任教師參與人次-國際學術合作
        ///// </summary>
        //[Display(Name = "國際學術合作")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_11_COUNT { get; set; }

        ///// <summary>
        ///// 專任教師參與人次-演講
        ///// </summary>
        //[Display(Name = "演講")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_12_COUNT { get; set; }

        ///// <summary>
        ///// 專任教師參與人次-研習活動
        ///// </summary>
        //[Display(Name = "研習活動")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_13_COUNT { get; set; }

        ///// <summary>
        ///// 專任教師參與人次-講學
        ///// </summary>
        //[Display(Name = "講學")]
        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        //public int D_14_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}