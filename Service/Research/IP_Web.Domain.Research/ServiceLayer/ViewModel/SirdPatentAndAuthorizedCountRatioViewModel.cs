using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdPatentAndAuthorizedCountRatioViewModel: IHasUniversityId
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
        public string BUILD_TYPE { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
           
        [Display(Name = "小計")]
        public int Roc_Total { get; set; }

		[Display(Name = "專利公告數")]
		public string Roc_Patent { get; set; }

		[Display(Name = "新品種數")]
        public string Roc_New_Item { get; set; }
            
        [Display(Name = "美國專利公告數")]
        public int Us_Total { get; set; }

		[Display(Name = "小計")]
		public int Other_Total { get; set; }

		[Display(Name = "專利公告數")]
        public string Other_Patent { get; set; }

        [Display(Name = "新品種數")]
        public string Other_New_Item { get; set; }

		[Display(Name = "小計")]
		public int Authorised_Total { get; set; }

		[Display(Name = "專利公告數")]
        public string Authorised_Patent { get; set; }

        [Display(Name = "新品種數")]
        public string Authorised_New_Item { get; set; }                 

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
