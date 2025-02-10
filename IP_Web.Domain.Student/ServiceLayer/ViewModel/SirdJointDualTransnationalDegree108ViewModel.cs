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
    public class SirdJointDualTransnationalDegree108ViewModel : AbstractViewModel, IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        //[Display(Name = "學期")]
        //public int SEMESTER { get; set; }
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
        //[Display(Name = "學系代碼")]
        //public string ISCED_ID { get; set; }
        //[Display(Name = "學制代碼")]
        //public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        //[Display(Name = "系所名稱")]
        //public string ISCED_NAME { get; set; }
        //[Display(Name = "學制班別")]
        //public string HEIP_SYSTEM_NAME { get; set; }

        [Display(Name = "國家別代碼")]
        public string NATION_ID { get; set; }

        [Display(Name = "合作學校國家(地區)別")]
        public string NATION_CHT_NAME { get; set; }


        [Display(Name = "區域別代碼")]
        public string AREA_ID { get; set; }
     
        [Display(Name = "合作學校國家(地區)區域別")]
        public string AREA { get; set; }
    
        //[Display(Name = "(雙聯學制)學校數")]
        //public int COOPERATION_SCHOOL { get; set; }

        [Display(Name = "與國外及兩岸學校建立姊妹校數(109.02新增)")]
        public string PartnerUiveristyCount { get; set; }

        [Display(Name = "建立跨國(境)學位合作(雙聯學制)學校數")]
        public int JointDualDegreeCount { get; set; }

        [Display(Name = "與國外及兩岸學校進行學術合作交流計畫之件數(109.02新增)")]
        public string AcademicExchangeCount { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        /// <summary>
        /// 學制排序
        /// </summary>
        [Display(Name = "學制排序")]
        public int SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
