using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class StatSchoolBuildingsAndAreaViewModel : IHasUniversityId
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

        [Display(Name = "縣市別代碼")]
        public string CITY_ID { get; set; }

        [Display(Name = "縣市別")]
        public string CITY { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "校舍總面積(平方公尺)")]
        public int BUILDINGS_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "教學研究用地面積(平方公尺)")]
        public int TEACHING_RESEARCH_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "行政用地面積(平方公尺)")]
        public int ADMINISTRATIVE_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "生活服務用地面積(平方公尺)")]
        public int LIFE_SERVICE_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他用地面積(平方公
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

        [Display(Name = "縣市別代碼")]
        public string CITY_ID { get; set; }

        [Display(Name = "縣市別")]
        public string CITY { get; set; }
               
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "校舍總樓地板面積")]
        public decimal DORM_FLOOR_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "校地面積總計")]
        public decimal SCHOOL_SPACE_AREA { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "小計")]
        public decimal TOTAL_SCHOOL_SPACE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "校舍基地")]
        public decimal DORM_SCHOOL_SPACE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "露天運動場地")]
        public decimal SPORT_SCHOOL_SPACE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他校地")]
        public decimal OTHER_SCHOOL_SPACE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "無法使用校地")]
        public decimal UNABLE_SCHOOL_SPACE { get; set; }
        
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
