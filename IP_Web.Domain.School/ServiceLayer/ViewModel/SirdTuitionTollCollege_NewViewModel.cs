using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdTuitionTollCollege_NewViewModel : IHasUniversityId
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

        //醫學系	牙醫學系	醫學院	工學院	理農學院	商學院	文法學院	其他

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "醫學系")]
        public string D_5_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "牙醫學系")]
        public string D_6_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "醫學院")]
        public string D_7_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "工學院")]
        public string D_8_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "理農學院")]
        public string D_9_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "商學院")]
        public string D_10_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "文法學院")]
        public string D_11_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他")]
        public string D_12_COUNT { get; set; }


        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "護理類")]
        public string D_17_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "衛生類")]
        public string D_18_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "家事類")]
        public string D_19_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "商業類")]
        public string D_20_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "工業類")]
        public string D_13_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "農業與食品類")]
        public string D_21_COUNT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "餐旅類")]
        public string D_22_COUNT { get; set; }


        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "藝術與設計類")]
        public string D_23_COUNT { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
