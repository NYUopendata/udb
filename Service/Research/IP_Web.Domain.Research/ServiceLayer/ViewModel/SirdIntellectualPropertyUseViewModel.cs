using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ViewModel
{
    public class SirdIntellectualPropertyUseViewModel: IHasUniversityId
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
        public string UNIVERSITY_TYPE { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        //        須繳交科發基金之金額 不須繳交科發基金之金額
        //科技部 經濟部 中研院 其他部會

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "國科會")]
        public decimal Tech_Dollar { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "經濟部")]
        public decimal Economic_Dollar { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "中研院")]
        public decimal Research_Total { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他部會")]
        public decimal Other_Total { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "不須繳交科發基金之金額")]
        public decimal Non_Total { get; set; }          
      

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
