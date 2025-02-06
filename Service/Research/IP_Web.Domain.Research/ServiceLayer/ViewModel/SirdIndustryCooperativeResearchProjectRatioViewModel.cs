using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdIndustryCooperativeResearchProjectRatioViewModel:IHasUniversityId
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

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "專任教師數")]
        public int TEACHER_COUNT { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "全校總經費(單位：元)")]
        public decimal TOTAL_FUNDS { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計")]
        public decimal SUBTTOTAL { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "政府部門資助")]
        public decimal GOVERNMENT { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "企業部門資助")]
        public decimal ENTERPRISE { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他單位資助")]
        public decimal OTHER { get; set; }

        [Display(Name = "承接計畫總經費佔全校總經費比率(%)")]
        public decimal FUNDS_RATIO { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "專任教師每師平均承接計畫總經費(單位：元)")]
        public decimal TEACHER_AVG_TOTAL_FUNDS { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
