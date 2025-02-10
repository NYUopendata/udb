using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdRegularTeacherSurveyProjectFundsViewModel: IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "設立別代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計")]
        public decimal Detials_Total { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "政府部門資助")]
        public decimal Gov_Total { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "企業部門資助")]
        public decimal Ent_Total { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他單位資助")]
        public decimal Other_Total { get; set; }
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "學校自籌經費")]
        public decimal Sch_Dollar { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "承接政府、企業及其他部門資助學術研究計畫經費(單位：元)")]
        public decimal Geo_Each_Teacher { get; set; }
        
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "承接學校自籌補助學術研究計畫經費(單位：元)")]
        public decimal S_Each_Teacher { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
