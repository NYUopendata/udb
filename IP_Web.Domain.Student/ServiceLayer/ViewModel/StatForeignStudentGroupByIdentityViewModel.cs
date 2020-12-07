using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Domain.ViewModel;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StatForeignStudentGroupByIdentityViewModel : AbstractViewModel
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

        [Display(Name = "學制代碼")]
        public string SYSTEM_ID { get; set; }
        [Display(Name = "學制班別(日間)")]
        public string SYSTEM_NAME { get; set; }
          
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }

        [Display(Name = "國家(地區)別代碼")]
        public string NATION_ID { get; set; }

        [Display(Name = "國家(地區)別")]
        public string NATION_CHT_NAME { get; set; }

        [Display(Name = "國家(地區)區域別代碼")]
        public string AREA_ID { get; set; }

        [Display(Name = "國家(地區)區域別")]
        public string AREA_CHT_NAME { get; set; }

        /// <summary>
        /// 境外學生總人數(A)(A=B+C+D+E)
        /// </summary>
        [Display(Name = "小計")]
        public int TOTAL { get; set; }       
        [Display(Name = "男")]
        public int TOTAL_MALE { get; set; }
        [Display(Name = "女")]
        public int TOTAL_FEMALE { get; set; }

        /// <summary>
        /// 外國學生人數(B)
        /// </summary>
        [Display(Name = "小計")]
        public int FOREIGN_TOTAL { get; set; }
        [Display(Name = "男")]
        public int FOREIGN_MALE { get; set; }
        [Display(Name = "女")]
        public int FOREIGN_FEMALE { get; set; }


        /// <summary>
        /// 僑生(C)
        /// </summary>
        [Display(Name = "小計")]
        public int OVERSEA_TOTAL { get; set; }
        [Display(Name = "男")]
        public int OVERSEA_MALE { get; set; }
        [Display(Name = "女")]
        public int OVERSEA_FEMALE { get; set; }


        /// <summary>
        /// 港澳生(D)
        /// </summary>
        [Display(Name = "小計")]
        public int HK_TOTAL { get; set; }
        [Display(Name = "男")]
        public int HK_MALE { get; set; }
        [Display(Name = "女")]
        public int HK_FEMALE { get; set; }


        /// <summary>
        /// 大陸地區(E)
        /// </summary>
        [Display(Name = "小計")]
        public int CHINA_TOTAL { get; set; }
        [Display(Name = "男")]
        public int CHINA_MALE { get; set; }
        [Display(Name = "女")]
        public int CHINA_FEMALE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
