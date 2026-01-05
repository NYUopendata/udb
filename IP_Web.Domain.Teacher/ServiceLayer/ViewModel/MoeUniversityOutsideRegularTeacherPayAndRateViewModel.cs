using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
      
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

        [Display(Name = "教師類別")]
        public string TEACHER_TYPE { get; set; }
        		
		[Display(Name = "教授_平均支給數額")]
        public string D_6_COUNT { get; set; }

        [Display(Name = "教授_與公立學校支給數額相較之比率(%)")]
        public string D_7_COUNT { get; set; }

        [Display(Name = "副教授_平均支給數額")]
        public string D_8_COUNT { get; set; }

        [Display(Name = "副教授_與公立學校支給數額相較之比率(%)")]
        public string D_9_COUNT { get; set; }

        [Display(Name = "助理教授_平均支給數額")]
        public string D_10_COUNT { get; set; }

        [Display(Name = "助理教授_與公立學校支給數額相較之比率(%)")]
        public string D_11_COUNT { get; set; }

        [Display(Name = "講師_平均支給數額")]
        public string D_12_COUNT { get; set; }

        [Display(Name = "講師_與公立學校支給數額相較之比率(%)")]
        public string D_13_COUNT { get; set; }
        
		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
