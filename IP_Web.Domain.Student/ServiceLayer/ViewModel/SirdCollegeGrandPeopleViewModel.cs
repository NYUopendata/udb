using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class SirdCollegeGrandPeopleViewModel: AbstractViewModel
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
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "學制代碼")]
        public string SYSTEM_ID { get; set; }
        [Display(Name = "學制班別")]
        public string SYSTEM_NAME { get; set; }
          
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }
        
        [Display(Name = "學院名稱")]
        public string COLLEGE_NAME { get; set; }

        [Display(Name = "學籍分組")]
        public string DEPARTMENT_GROUP { get; set; }

        /// <summary>
        /// 畢業授予學位
        /// </summary>
        [Display(Name = "中文名稱")]
        public string DEGREE_CHINESE_NAME { get; set; }       
        [Display(Name = "全稱")]
        public string DEGREE_ENGLISH_NAME { get; set; }
        [Display(Name = "簡稱")]
        public string DEGREE_ENGLISH_SHORT_NAME { get; set; }

        /// <summary>
        /// 畢業總人數
        /// </summary>
        [Display(Name = "男")]
        public string GRADUATION_MALE_COUNT { get; set; }
        [Display(Name = "女")]
        public string GRADUATION_FEMALE_COUNT { get; set; }
        [Display(Name = "小計")]
        public string GRADUATION_TOTAL_COUNT { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
