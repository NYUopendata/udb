using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ViewModel
{
    public class SirdAssistancesForStudentResourceViewModel: IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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

        /// <summary>
        /// 學校「自籌」補助學生相關助學措施之金額-生活助學金
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "生活助學金")]
        public decimal LIFE_SUPPORT { get; set; }

        /// <summary>
        /// 學校「自籌」補助學生相關助學措施之金額-緊急紓困助學金
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "緊急紓困助學金")]
        public decimal EMERGENCY_RELIEF { get; set; }

        /// <summary>
        /// 學校「自籌」補助學生相關助學措施之金額-住宿優惠
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "校內住宿優惠")]
        public decimal ACCOMMODATION_OFFER { get; set; }

        /// <summary>
        /// 學校「自籌」補助學生相關助學措施之金額-工讀助學金
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "工讀助學金")]
        public decimal WORK_STUDY_GRANT { get; set; }

        /// <summary>
        /// 學校「自籌」補助學生相關助學措施之金額-研究生獎助學金
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "研究生獎助學金")]
        public decimal GRADUATE { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
