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
    public class SirdJointDualDegreeStudentViewModel : AbstractViewModel, IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [Display(Name = "學制班別(日間)")]
        public string HEIP_SYSTEM_NAME { get; set; }

        [Display(Name = "在學學生數")]
        public int SubTotal { get; set; }

        [Display(Name = "區域別代碼")]
        public string AREA_ID { get; set; }

        [Display(Name = "合作學校國家(地區)區域別")]
        public string AREA { get; set; }

        [Display(Name = "國家別代碼")]
        public string NATION_ID { get; set; }

        [Display(Name = "合作學校國家(地區)別(109.02新增)")]
        public string NATION_CHT_NAME { get; set; }

        /// <summary>
        /// 修讀雙聯學制學生人數-本國學生
        /// </summary>
        [Display(Name = "小計")]
        public int L_SubTotal { get; set; }

        [Display(Name = "男")]
        public int L_Male { get; set; }

        [Display(Name = "女")]
        public int L_Female { get; set; }


        /// <summary>
        /// 修讀雙聯學制學生人數-外國學生
        /// </summary>
        [Display(Name = "小計")]
        public int F_SubTotal { get; set; }

        [Display(Name = "男")]
        public int F_Male { get; set; }

        [Display(Name = "女")]
        public int F_Female { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 學制排序
        /// </summary>
        //[Display(Name = "學制排序")]
        //public int SORTING_CODE { get; set; }
    }
}
